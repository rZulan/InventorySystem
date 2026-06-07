namespace Application.Common.Results
{
    public class Result<T>
    {
        public bool Succeeded { get; init; }
        public T? Data { get; init; }
        public string[] Errors { get; init; } = [];

        public static Result<T> Success(T? data) => new() { Succeeded = true, Data = data, Errors = [] };
        public static Result<T> Failure(string[] errors) => new() { Succeeded = false, Errors = errors };
    }
}
