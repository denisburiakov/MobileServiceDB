using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileServiceSite.Models;

/// <summary>
/// Деталь, заказанная для конкретного заказа.
/// Название и цена сохраняются на момент заказа, чтобы история заказа
/// не менялась при редактировании каталога деталей.
/// </summary>
public partial class OrderDetail
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    /// <summary>Ссылка на деталь из каталога (может быть null, если деталь удалили)</summary>
    public int? DetailId { get; set; }

    public string TypeOfDetail { get; set; } = null!;

    public string ProducerDet { get; set; } = null!;

    public int Quantity { get; set; } = 1;

    /// <summary>Цена за одну штуку на момент заказа</summary>
    public int CostOfDetail { get; set; }

    public DateTime OrderedAt { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Detail? Detail { get; set; }

    /// <summary>Стоимость всех штук этой детали в заказе</summary>
    [NotMapped]
    public int TotalCost => Quantity * CostOfDetail;
}
