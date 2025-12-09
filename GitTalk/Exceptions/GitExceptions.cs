namespace GitTalk.Exceptions;

public class GitOperationException : Exception
{
    public GitOperationException(string message) : base(message)
    {
    }

    public GitOperationException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}

public class RepositoryNotFoundException : GitOperationException
{
    public RepositoryNotFoundException(string path) 
        : base($"Git repository not found at path: {path}")
    {
    }
}

public class InvalidRepositoryException : GitOperationException
{
    public InvalidRepositoryException(string message) : base(message)
    {
    }

    public InvalidRepositoryException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
