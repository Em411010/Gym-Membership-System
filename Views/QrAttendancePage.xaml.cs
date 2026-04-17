using System;
using System.IO;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using System.Threading.Tasks;
using GymMembership.Models;
using GymMembership.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Windows.Graphics.Imaging;
using Windows.Media;
using Windows.Media.Capture;
using Windows.Media.Capture.Frames;
using Windows.UI;
using WinUIColors = Microsoft.UI.Colors;
using ZXing;

namespace GymMembership.Views;

public sealed partial class QrAttendancePage : Page
{
    public QrAttendanceViewModel ViewModel { get; } = new();

    private MediaCapture?         _mediaCapture;
    private MediaFrameReader?     _frameReader;
    private SoftwareBitmapSource? _previewSource;
    private DispatcherTimer?      _cooldownTimer;

    // Interlocked guards (0 = free, 1 = busy)
    private int  _handlingFrame = 0;
    private int  _qrDecoding    = 0;
    private int  _frameSkip     = 0;

    private DateTime _lastScanTime = DateTime.MinValue;
    private const int CooldownMs   = 2500;

    private readonly BarcodeReaderGeneric _decoder = new()
    {
        AutoRotate = true,
        Options = new ZXing.Common.DecodingOptions
        {
            TryInverted     = true,
            PossibleFormats = new[] { ZXing.BarcodeFormat.QR_CODE }
        }
    };

    public QrAttendancePage()
    {
        this.InitializeComponent();
        ViewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ViewModel.MemberQrImage) && ViewModel.MemberQrImage != null)
                LoadQrImage(ViewModel.MemberQrImage);
            if (e.PropertyName == nameof(ViewModel.ResultType))
                UpdateResultStyle();
        };
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadRecentScansCommand.Execute(null);
        ScanBox.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
    }

    protected override async void OnNavigatingFrom(NavigatingCancelEventArgs e)
    {
        base.OnNavigatingFrom(e);
        await StopCameraAsync();
    }

    private void ScanBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
        {
            ViewModel.ProcessScanCommand.Execute(null);
            ScanBox.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
        }
    }

    private void ForceTimeOut_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is GymMembership.Models.Attendance attendance)
            ViewModel.ForceTimeOutCommand.Execute(attendance.AttendanceId);
    }

    private async void CameraToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (CameraToggle.IsOn)
            await StartCameraAsync();
        else
            await StopCameraAsync();
    }

    private async Task StartCameraAsync()
    {
        try
        {
            CameraPanel.Visibility = Visibility.Visible;
            SetScanDot(WinUIColors.Orange, "Starting camera...");

            _mediaCapture = new MediaCapture();
            await _mediaCapture.InitializeAsync(new MediaCaptureInitializationSettings
            {
                StreamingCaptureMode = StreamingCaptureMode.Video
            });

            // Find first available video frame source
            MediaFrameSource? frameSource = null;
            foreach (var src in _mediaCapture.FrameSources.Values)
            {
                if (src.Info.MediaStreamType == MediaStreamType.VideoPreview ||
                    src.Info.MediaStreamType == MediaStreamType.VideoRecord)
                {
                    frameSource = src;
                    break;
                }
            }
            if (frameSource == null)
                throw new Exception("No video frame source found on this device.");

            // No subtype specified � use native camera format (usually NV12 D3D).
            // Conversion to BGRA8 is done in OnFrameArrived via VideoFrame.CopyToAsync.
            _frameReader = await _mediaCapture.CreateFrameReaderAsync(frameSource);
            _frameReader.AcquisitionMode = MediaFrameReaderAcquisitionMode.Realtime;
            _frameReader.FrameArrived += OnFrameArrived;

            _previewSource = new SoftwareBitmapSource();
            CameraPreview.Source = _previewSource;

            await _frameReader.StartAsync();
            SetScanDot(WinUIColors.LimeGreen, "Scanning...");

            _cooldownTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
            _cooldownTimer.Tick += CooldownTick;
            _cooldownTimer.Start();
        }
        catch (Exception ex)
        {
            CameraPanel.Visibility = Visibility.Collapsed;
            CameraToggle.IsOn = false;
            await new ContentDialog
            {
                Title = "Camera Error",
                Content = $"Could not start camera.\n\n{ex.Message}",
                CloseButtonText = "OK",
                XamlRoot = XamlRoot
            }.ShowAsync();
        }
    }

    private async Task StopCameraAsync()
    {
        _cooldownTimer?.Stop();
        _cooldownTimer = null;

        if (_frameReader != null)
        {
            _frameReader.FrameArrived -= OnFrameArrived;
            await _frameReader.StopAsync();
            _frameReader.Dispose();
            _frameReader = null;
        }

        if (_mediaCapture != null)
        {
            _mediaCapture.Dispose();
            _mediaCapture = null;
        }

        CameraPreview.Source = null;
        _previewSource = null;
        CameraPanel.Visibility = Visibility.Collapsed;
    }

    private void CooldownTick(object? s, object e)
    {
        var elapsed = (DateTime.Now - _lastScanTime).TotalMilliseconds;
        if (elapsed < CooldownMs)
        {
            CooldownText.Text = $"cooldown {(CooldownMs - elapsed) / 1000.0:F1}s";
            SetScanDot(WinUIColors.Orange, "Waiting...");
        }
        else
        {
            CooldownText.Text = string.Empty;
            SetScanDot(WinUIColors.LimeGreen, "Scanning...");
        }
    }

    /// <summary>
    /// Called on a background thread by MediaFrameReader.
    /// Uses VideoFrame.CopyToAsync for robust NV12/YUY2 -> BGRA8 conversion
    /// without relying on SoftwareBitmap.Convert (which fails on D3D/NV12).
    /// </summary>
    private async void OnFrameArrived(MediaFrameReader sender, MediaFrameArrivedEventArgs args)
    {
        // One frame at a time
        if (Interlocked.CompareExchange(ref _handlingFrame, 1, 0) != 0) return;

        try
        {
            using var frameRef = sender.TryAcquireLatestFrame();
            var vmf = frameRef?.VideoMediaFrame;
            if (vmf == null) return;

            // Wrap whatever the camera gave us (D3D surface or software bitmap)
            VideoFrame? srcFrame = null;
            if (vmf.SoftwareBitmap != null)
                srcFrame = VideoFrame.CreateWithSoftwareBitmap(vmf.SoftwareBitmap);
            else if (vmf.Direct3DSurface != null)
                srcFrame = VideoFrame.CreateWithDirect3D11Surface(vmf.Direct3DSurface);

            if (srcFrame == null) return;

            // Destination: 640x480 BGRA8 Premultiplied (required by SoftwareBitmapSource)
            var destBmp   = new SoftwareBitmap(BitmapPixelFormat.Bgra8, 640, 480, BitmapAlphaMode.Premultiplied);
            using var destFrame = VideoFrame.CreateWithSoftwareBitmap(destBmp);

            try
            {
                // This handles ALL format conversions (NV12, YUY2, BGRA�) correctly
                await srcFrame.CopyToAsync(destFrame);
            }
            catch
            {
                srcFrame.Dispose();
                destBmp.Dispose();
                return;
            }
            srcFrame.Dispose();
            // destFrame (using) disposes its wrapper here, NOT the SoftwareBitmap

            // Copy pixel bytes for ZXing (BGRA32 format)
            byte[] buf = new byte[640 * 480 * 4];
            destBmp.CopyToBuffer(buf.AsBuffer());

            // Update preview on UI thread every 3rd frame (~10 fps display)
            if (Interlocked.Increment(ref _frameSkip) % 3 == 0)
            {
                var uiBmp = destBmp;
                DispatcherQueue.TryEnqueue(async () =>
                {
                    try
                    {
                        if (_previewSource != null)
                            await _previewSource.SetBitmapAsync(uiBmp);
                        else
                            uiBmp.Dispose();
                    }
                    catch { uiBmp.Dispose(); }
                });
            }
            else
                destBmp.Dispose();

            // QR decode � skip if cooldown active or already running
            if ((DateTime.Now - _lastScanTime).TotalMilliseconds < CooldownMs) return;
            if (Interlocked.CompareExchange(ref _qrDecoding, 1, 0) != 0) return;

            var capBuf = buf;
            _ = Task.Run(() =>
            {
                try
                {
                    var lum = new RGBLuminanceSource(capBuf, 640, 480,
                        RGBLuminanceSource.BitmapFormat.BGRA32);
                    var result = _decoder.Decode(lum);
                    if (result != null)
                    {
                        _lastScanTime = DateTime.Now;
                        DispatcherQueue.TryEnqueue(() =>
                        {
                            ViewModel.ScanInput = result.Text;
                            ViewModel.ProcessScanCommand.Execute(null);
                        });
                    }
                }
                finally { Interlocked.Exchange(ref _qrDecoding, 0); }
            });
        }
        finally { Interlocked.Exchange(ref _handlingFrame, 0); }
    }

    private void SetScanDot(Color color, string status)
    {
        ScanDot.Fill        = new SolidColorBrush(color);
        ScanStatusText.Text = status;
    }

    private async void LoadQrImage(byte[] imageBytes)
    {
        var bmp = new BitmapImage();
        using var stream = new MemoryStream(imageBytes);
        await bmp.SetSourceAsync(stream.AsRandomAccessStream());
        ScanQrImage.Source = bmp;
    }

    private void UpdateResultStyle()
    {
        switch (ViewModel.ResultType)
        {
            case "success":
                ResultPanel.Background = new SolidColorBrush(Color.FromArgb(30, 76, 175, 80));
                ResultText.Foreground  = new SolidColorBrush(Color.FromArgb(255, 76, 175, 80));
                break;
            case "error":
                ResultPanel.Background = new SolidColorBrush(Color.FromArgb(30, 244, 67, 54));
                ResultText.Foreground  = new SolidColorBrush(Color.FromArgb(255, 244, 67, 54));
                break;
            default:
                ResultPanel.Background = null;
                break;
        }
    }
}
