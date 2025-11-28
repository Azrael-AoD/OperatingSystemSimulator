namespace OperatingSystemSimulator.FileSystem
{
    public interface IFileSystem
    {

        //existence check for files or folders.
        bool Exists(string path);

        //overwrite or create a file with the given text.
        void WriteAllText(string path, string content);

        //read the full file contents as a string.
        string ReadAllText(string path);

        //delete a file or folder entry
        void Delete(string path);

        //list files under a given folder. empty string means "everything".
        IReadOnlyList<FileEntry> ListFiles(string folder = "");

        void CreateFolder(string path);

        //create an empty file
        void TouchFile(string path);
    }
}
