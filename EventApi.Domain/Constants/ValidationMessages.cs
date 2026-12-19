namespace EventApi.Domain.Constants;

/// <summary>
/// Класс с сообщениями об ошибках валидации.
/// </summary>
public static class ValidationMessages
{
    /// <summary>
    /// Сообщение об обязательности заголовка.
    /// </summary>
    public const string TitleRequired = "Параметр Title обязателен для заполнения.";

    /// <summary>
    /// Сообщение о максимальной длине заголовка.
    /// </summary>
    public const string TitleTooLong = "Параметр Title не должен превышать 250 символов.";

    /// <summary>
    /// Сообщение о максимальной длине описания.
    /// </summary>
    public const string DescriptionTooLong = "Параметр Description не должен превышать 2000 символов.";

    /// <summary>
    /// Сообщение об обязательности для даты начала.
    /// </summary>
    public const string StartAtRequired = "Параметр StartAt обязателен для заполнения.";

    /// <summary>
    /// Сообщение об обязательности для даты окончания.
    /// </summary>
    public const string EndAtRequired = "Параметр EndAt обязателен для заполнения.";

    /// <summary>
    /// Сообщение о некорректной дате завершения.
    /// </summary>
    public const string EndAtMustBeAfterStartAt = "Параметр EndAt должен быть позднее, чем StartAt.";

    /// <summary>
    /// Сообщение о минимально допустимом номере страницы.
    /// </summary>
    public const string PageMin = "Параметр Page должен быть больше нуля.";

    /// <summary>
    /// Сообщение о максимально допустимом номере страницы.
    /// </summary>
    public const string PageMax = "Параметр Page превышает максимальное значение.";

    /// <summary>
    /// Сообщение о некорректном количестве элементов на странице.
    /// </summary>
    public const string PageSizeRange = "Параметр PageSize должен быть в пределах от 1 до 100 включительно.";

    /// <summary>
    /// Сообщение о некорректном значении.
    /// </summary>
    public const string InvalidValue = "Некорректное значение.";

    /// <summary>
    /// Сообщение об обязательности количества мест.
    /// </summary>
    public const string TotalSeatsRequired = "Параметр TotalSeats обязателен для заполнения.";

    /// <summary>
    /// Сообщение о минимальном допустимом количестве мест.
    /// </summary>
    public const string TotalSeatsMin = "Параметр TotalSeats должен быть больше нуля.";

    /// <summary>
    /// Сообщение об обязательности логина.
    /// </summary>
    public const string LoginRequired = "Параметр Login обязателен для заполнения.";

    /// <summary>
    /// Сообщение о некорректной длине логина.
    /// </summary>
    public const string LoginLengthRange = "Длина параметра Login должна составлять от 3 до 64 символов.";

    /// <summary>
    /// Сообщение об обязательности пароля.
    /// </summary>
    public const string PasswordRequired = "Параметр Password обязателен для заполнения.";

    /// <summary>
    /// Сообщение о некорректной длине пароля.
    /// </summary>
    public const string PasswordLengthRange = "Длина параметра Password должна составлять от 8 до 256 символов.";

    /// <summary>
    /// Сообщение об обязательности хеша пароля.
    /// </summary>
    public const string PasswordHashRequired = "Параметр PasswordHash обязателен для заполнения.";

    /// <summary>
    /// Сообщение о неправильном логине или пароле.
    /// </summary>
    public const string InvalidCredentials = "Неправильный логин или пароль.";

    /// <summary>
    /// Сообщение о занятом логине.
    /// </summary>
    public const string LoginAlreadyTaken = "Это имя пользователя занято. Попробуйте другое.";

    /// <summary>
    /// Сообщение о некорректной роли.
    /// </summary>
    public const string RoleInvalid = "Указана некорректная роль.";
}
