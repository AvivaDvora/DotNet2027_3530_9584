namespace BO;

[Serializable]
public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string? message) : base(message) { }

    public BlDoesNotExistException(string? message, Exception? innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string? message) : base(message) { }

    public BlAlreadyExistsException(string? message, Exception? innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlNullReferenceException : Exception
{
    public BlNullReferenceException(string? message) : base(message) { }

    public BlNullReferenceException(string? message, Exception? innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlInvalidInputException : Exception
{
    public BlInvalidInputException(string? message) : base(message) { }

    public BlInvalidInputException(string? message, Exception? innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlEntityNotFoundException : Exception
{
    public BlEntityNotFoundException(string? message) : base(message) { }

    public BlEntityNotFoundException(string? message, Exception? innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlDataCorruptionException : Exception
{
    public BlDataCorruptionException(string? message) : base(message) { }

    public BlDataCorruptionException(string? message, Exception? innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlConfigException : Exception
{
    public BlConfigException(string? message) : base(message) { }

    public BlConfigException(string? message, Exception? innerException)
        : base(message, innerException) { }
}


