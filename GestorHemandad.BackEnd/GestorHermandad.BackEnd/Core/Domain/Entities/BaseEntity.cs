/// <summary>
/// 
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// 
    /// </summary>
    public bool Enabled { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string? IUser { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public DateTime? IDate { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string? UUser { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public DateTime? UDate { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string? IComments { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string? UComments { get; set; }
}
