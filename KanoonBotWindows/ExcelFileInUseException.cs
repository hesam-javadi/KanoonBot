namespace KanoonBotWindows
{
    /// <summary>
    /// Thrown when an Excel file cannot be written because it is locked by another process (e.g. open in Excel).
    /// </summary>
    public sealed class ExcelFileInUseException : Exception
    {
        public ExcelFileInUseException(string? message = null, Exception? innerException = null)
            : base(message ?? "The file is being used by another process.", innerException)
        {
        }
    }
}
