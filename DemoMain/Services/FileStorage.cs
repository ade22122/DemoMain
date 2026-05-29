using System.IO;

namespace DemoMain.Services;

/// <summary>
/// Общие операции с изображениями товаров и ресурсами проекта.
/// Картинки кладутся и в проект, и рядом с exe, чтобы они сразу отображались после выбора.
/// </summary>
public static class FileStorage
{
    public const long MaxPhotoSize = 2 * 1024 * 1024;

    public static string DefaultImportFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "OneDrive", "Desktop", "Новая папка (4)", "import");

    public static string ProjectFolder
    {
        get
        {
            var folder = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

            while (folder != null && !File.Exists(Path.Combine(folder.FullName, "DemoMain.csproj")))
            {
                folder = folder.Parent;
            }

            return folder?.FullName ?? AppDomain.CurrentDomain.BaseDirectory;
        }
    }

    public static string ProjectResFolder => Path.Combine(ProjectFolder, "Res");
    public static string OutputResFolder => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Res");

    public static void EnsureResourceFolders()
    {
        Directory.CreateDirectory(ProjectResFolder);
        Directory.CreateDirectory(OutputResFolder);
    }

    public static string SaveProductPhoto(string sourcePath, string article)
    {
        EnsureResourceFolders();

        var extension = Path.GetExtension(sourcePath);
        var cleanArticle = string.Join("_", article.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        var fileName = "product_" + cleanArticle + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;

        CopyToResourceFolders(sourcePath, fileName);
        return "Res/" + fileName;
    }

    public static string SaveImportedPhoto(string importFolder, string photoFileName)
    {
        if (string.IsNullOrWhiteSpace(photoFileName))
        {
            return "Res/picture.png";
        }

        var source = Path.Combine(importFolder, photoFileName);
        if (!File.Exists(source))
        {
            return "Res/picture.png";
        }

        CopyToResourceFolders(source, Path.GetFileName(photoFileName));
        return "Res/" + Path.GetFileName(photoFileName);
    }

    public static void CopyImportImages(string importFolder)
    {
        if (!Directory.Exists(importFolder))
        {
            return;
        }

        EnsureResourceFolders();
        foreach (var file in Directory.GetFiles(importFolder)
                     .Where(x => IsImageExtension(Path.GetExtension(x))))
        {
            CopyToResourceFolders(file, Path.GetFileName(file));
        }
    }

    public static void DeleteProductPhoto(string photo)
    {
        if (string.IsNullOrWhiteSpace(photo))
        {
            return;
        }

        var fileName = Path.GetFileName(photo);
        if (!fileName.StartsWith("product_", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        DeleteFile(Path.Combine(ProjectResFolder, fileName));
        DeleteFile(Path.Combine(OutputResFolder, fileName));
    }

    public static string ResolvePhotoPath(string photo)
    {
        EnsureResourceFolders();

        var fileName = GetFileName(photo);
        var outputPath = Path.Combine(OutputResFolder, fileName);
        var projectPath = Path.Combine(ProjectResFolder, fileName);

        if (File.Exists(outputPath))
        {
            return outputPath;
        }

        if (File.Exists(projectPath))
        {
            return projectPath;
        }

        // Если БД уже заполнена, а картинки еще не скопированы в проект, берем их из папки import.
        var importPath = Path.Combine(DefaultImportFolder, fileName);
        if (File.Exists(importPath))
        {
            CopyToResourceFolders(importPath, fileName);
            return File.Exists(outputPath) ? outputPath : projectPath;
        }

        return Path.Combine(ProjectResFolder, "picture.png");
    }

    private static string GetFileName(string photo)
    {
        if (string.IsNullOrWhiteSpace(photo))
        {
            return "picture.png";
        }

        // В БД пути хранятся как Res/1.jpg, поэтому приводим разделители к формату Windows.
        return Path.GetFileName(photo.Replace('/', Path.DirectorySeparatorChar));
    }

    private static void CopyToResourceFolders(string sourcePath, string fileName)
    {
        EnsureResourceFolders();

        var projectPath = Path.Combine(ProjectResFolder, fileName);
        var outputPath = Path.Combine(OutputResFolder, fileName);

        if (!string.Equals(sourcePath, projectPath, StringComparison.OrdinalIgnoreCase))
        {
            File.Copy(sourcePath, projectPath, true);
        }

        if (!string.Equals(sourcePath, outputPath, StringComparison.OrdinalIgnoreCase))
        {
            File.Copy(sourcePath, outputPath, true);
        }
    }

    private static bool IsImageExtension(string extension)
    {
        return extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
               || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
               || extension.Equals(".png", StringComparison.OrdinalIgnoreCase)
               || extension.Equals(".ico", StringComparison.OrdinalIgnoreCase);
    }

    private static void DeleteFile(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
