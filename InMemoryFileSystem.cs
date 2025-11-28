namespace OperatingSystemSimulator.FileSystem
{
    public sealed class InMemoryFileSystem : IFileSystem
    {
        private readonly Dictionary<string, FileEntry> files =
            new(StringComparer.OrdinalIgnoreCase);

        //clean up the path so we don't accidentally store duplicates.
        private string Normalize(string path)
        {
            path = path.Replace('\\', '/').Trim();
            if (path.StartsWith("/")) path = path[1..];
            return path;
        }

        public bool Exists(string path)
        {
            return files.ContainsKey(Normalize(path));
        }

        public void WriteAllText(string path, string content)
        {
            path = Normalize(path);

            if (files.TryGetValue(path, out var entry))
            {
                if (entry.IsDirectory)
                    throw new InvalidOperationException("Cannot write into a directory.");

                //overwrite the file contents
                entry.Content = content;
                entry.ModifiedAt = DateTime.Now;
                return;
            }

            //if it doesn't exist create a new file entry.
            files[path] = new FileEntry(path, content, isDirectory: false);
        }

        public string ReadAllText(string path)
        {
            path = Normalize(path);

            if (!files.TryGetValue(path, out var entry))
                throw new InvalidOperationException($"File '{path}' does not exist.");

            if (entry.IsDirectory)
                throw new InvalidOperationException("Cannot read a directory as text.");

            return entry.Content;
        }

        public void Delete(string path)
        {
            path = Normalize(path);
            files.Remove(path);
        }

        public IReadOnlyList<FileEntry> ListFiles(string folder = "")
        {
            folder = Normalize(folder);

            //if folder is empty show everything otherwise filter by prefix.
            return files.Values
                .Where(f => string.IsNullOrEmpty(folder) ||
                            f.Path.Equals(folder, StringComparison.OrdinalIgnoreCase) ||
                            f.Path.StartsWith(folder + "/", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f.Path)
                .ToList();
        }

        public void CreateFolder(string path)
        {
            path = Normalize(path);

            if (files.TryGetValue(path, out var existing))
            {
                if (!existing.IsDirectory)
                    throw new InvalidOperationException("A file with that name already exists.");
                return;
            }

            files[path] = new FileEntry(path, "", isDirectory: true);
        }

        public void TouchFile(string path)
        {
            path = Normalize(path);

            if (files.TryGetValue(path, out var entry))
            {
                if (entry.IsDirectory)
                    throw new InvalidOperationException("Cannot touch a directory as a file.");

                entry.ModifiedAt = DateTime.Now;
                return;
            }

            //if the file didn't exist, create an empty one.
            files[path] = new FileEntry(path, "", isDirectory: false);
        }
    }
}
