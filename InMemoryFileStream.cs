namespace OperatingSystemSimulator.FileSystem
{
    //loads text into memory, lets you change it and saves it back when closed.
    public sealed class InMemoryFileStream : IDisposable
    {
        private readonly IFileSystem fs;
        private readonly string path;

        //keep the entire file content as one string.
        private string content;

        //if true, overwrite the file when saving.
        private readonly bool writeMode;

        private bool closed;

        public InMemoryFileStream(IFileSystem fs, string path, bool write = false)
        {
            this.fs = fs;
            this.path = path;
            this.writeMode = write;

            //if the file already exists, load its text otherwise treat it as empty.
            if (fs.Exists(path))
                content = fs.ReadAllText(path);
            else
                content = "";
        }

        //return the full text content as a string.
        public string ReadAll()
        {
            if (closed)
                throw new ObjectDisposedException(nameof(InMemoryFileStream));

            return content;
        }

        //replace the full text with something new.
        public void WriteAll(string text)
        {
            if (closed)
                throw new ObjectDisposedException(nameof(InMemoryFileStream));

            if (!writeMode)
                throw new InvalidOperationException("Stream is read-only.");

            content = text;
        }

        //save the changes back into the file system.
        public void Save()
        {
            if (closed)
                return;

            if (writeMode)
                fs.WriteAllText(path, content);
        }

        public void Close()
        {
            if (!closed)
            {
                Save();
                closed = true;
            }
        }

        public void Dispose()
        {
            Close();
        }
    }
}
