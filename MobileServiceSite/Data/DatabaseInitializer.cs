using Microsoft.EntityFrameworkCore;

namespace MobileServiceSite.Data;

/// <summary>
/// Создаёт базу и недостающие таблицы.
/// EnsureCreated() ничего не делает, если база уже существует,
/// поэтому таблицы заказов и заказанных деталей создаём отдельно через IF NOT EXISTS,
/// а новую колонку work_price добавляем через ALTER TABLE.
/// </summary>
public static class DatabaseInitializer
{
    private const string CreateOrdersTableSql = @"
CREATE TABLE IF NOT EXISTS orders (
    id integer PRIMARY KEY,
    client_id integer NOT NULL REFERENCES clients(id),
    device_id integer NOT NULL REFERENCES devices(id),
    description varchar(500) NOT NULL,
    price integer,
    work_price integer,
    status varchar(30) NOT NULL DEFAULT 'Created',
    created_at timestamp NOT NULL DEFAULT now(),
    price_set_at timestamp,
    paid_at timestamp
);
ALTER TABLE orders ADD COLUMN IF NOT EXISTS work_price integer;
CREATE INDEX IF NOT EXISTS idx_orders_client_id ON orders(client_id);

CREATE TABLE IF NOT EXISTS order_details (
    id integer PRIMARY KEY,
    order_id integer NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    detail_id integer REFERENCES details(id) ON DELETE SET NULL,
    type_of_detail varchar(50) NOT NULL,
    producer_det varchar(50) NOT NULL,
    quantity integer NOT NULL DEFAULT 1,
    cost_of_detail integer NOT NULL,
    ordered_at timestamp NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS idx_order_details_order_id ON order_details(order_id);";

    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();
        context.Database.ExecuteSqlRaw(CreateOrdersTableSql);
    }
}
