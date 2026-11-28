namespace ClinicReception.Core.Domain;

public enum VisitStatus
{
    /// <summary>
    /// Новий запис на прийом.
    /// </summary>
    New = 0,

    /// <summary>
    /// Підтверджений запис.
    /// </summary>
    Confirmed = 1,

    /// <summary>
    /// Прийом завершено.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Запис скасовано.
    /// </summary>
    Cancelled = 3,

    /// <summary>
    /// Запис перенесено.
    /// </summary>
    Rescheduled = 4,
}
