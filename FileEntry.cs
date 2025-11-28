using System;

namespace OperatingSystemSimulator.FileSystem
{
    //represents either a file or a folder in the in-memory file system.
    public sealed class FileEntry
    {
        public string Path { get; set; }

        //for files, store the full text content here. Folders keep this empty.
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        //true for folders, false for files.
        public bool IsDirectory { get; set; }

        //for directories we set size 0. for files we count characters.
        public int Size => IsDirectory ? 0 : (Content?.Length ?? 0);

        public FileEntry(string path, string content, bool isDirectory = false)
        {
            Path = path;
            Content = content;
            IsDirectory = isDirectory;
            CreatedAt = DateTime.Now;
            ModifiedAt = CreatedAt;
        }
    }
}
