using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Services;

public class SettingsService
{
    public Setting GetSettings()
    {
        using var db = new GymDbContext();
        return db.Settings.FirstOrDefault() ?? new Setting();
    }

    public void SaveSettings(Setting settings)
    {
        using var db = new GymDbContext();
        var existing = db.Settings.FirstOrDefault();
        if (existing == null)
        {
            settings.CreatedAt = DateTime.Now;
            settings.UpdatedAt = DateTime.Now;
            db.Settings.Add(settings);
        }
        else
        {
            existing.GymName = settings.GymName;
            existing.GymAddress = settings.GymAddress;
            existing.ContactNumber = settings.ContactNumber;
            existing.LogoPath = settings.LogoPath;
            existing.WalkInFee = settings.WalkInFee;
            existing.UpdatedAt = DateTime.Now;
        }
        db.SaveChanges();
    }

    public string BackupDatabase()
    {
        var sourceFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GymMembership");
        var sourcePath = Path.Combine(sourceFolder, "gym.db");

        var backupFolder = Path.Combine(sourceFolder, "Backups");
        Directory.CreateDirectory(backupFolder);

        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupPath = Path.Combine(backupFolder, $"gym_backup_{timestamp}.db");

        if (File.Exists(sourcePath))
        {
            File.Copy(sourcePath, backupPath, true);
            return backupPath;
        }

        throw new FileNotFoundException("Database file not found");
    }

    public void RestoreDatabase(string backupPath)
    {
        var targetFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GymMembership");
        var targetPath = Path.Combine(targetFolder, "gym.db");

        if (!File.Exists(backupPath))
            throw new FileNotFoundException("Backup file not found");

        File.Copy(backupPath, targetPath, true);
    }
}
