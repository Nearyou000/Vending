using Vending.Core.Entities;
using Vending.Core.Enums;
using Vending.Data.Context;

namespace Vending.Data.Data;

public static class DbInitializer
{
    public static void Seed(VendingDbContext context)
    {
        if (context.Users.Any()) return; // уже заполнена

        var users = new List<User>
        {
            new() { FullName = "Иванов Алексей Петрович", Email = "alex.ivanov@example.com", Phone = "+79161234567", Role = UserRole.Admin, PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123") },
            new() { FullName = "Петрова Мария Ивановна", Email = "maria.petrova@mail.ru", Phone = "+79032345678", Role = UserRole.Operator, PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator1") },
            new() { FullName = "Сидоров Дмитрий Викторович", Email = "dmitry.sidorov@yandex.ru", Phone = "+79263456789", Role = UserRole.Operator, PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator2") },
            new() { FullName = "Кузнецова Елена Павловна", Email = "elena.kuznetsova@gmail.com", Phone = "+79154567890", Role = UserRole.Operator, PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator3") },
            new() { FullName = "Морозов Роман Николаевич", Email = "roman.morozov@company.org", Phone = "+79095678901", Role = UserRole.Admin, PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin456") },
            new() { FullName = "Волкова Татьяна Леонидовна", Email = "tatjana.volkova@example.net", Phone = "+79256789012", Role = UserRole.Operator, PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator4") },
            new() { FullName = "Алексеев Сергей Михайлович", Email = "sergey.alekseev@biz.ru", Phone = "+79107890123", Role = UserRole.Operator, PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator5") },
            new() { FullName = "Никитина Ольга Александровна", Email = "olga.nikitina@proton.me", Phone = "+79058901234", Role = UserRole.Operator, PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator6") },
            new() { FullName = "Фёдоров Игорь Борисович", Email = "igor.fedorov@outlook.com", Phone = "+79279012345", Role = UserRole.Admin, PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin789") },
            new() { FullName = "Григорьева Наталья Константиновна", Email = "natalia.grigorieva@mail.com", Phone = "+79010123456", Role = UserRole.Admin, PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin000") },
        };
        context.Users.AddRange(users);
        context.SaveChanges();

        var companies = new List<Company>
        {
            new() { Name = "ООО «ВендТех»" },
            new() { Name = "АО «КофеМаш»" },
            new() { Name = "ЗАО «СнекВенд»" },
            new() { Name = "ООО «АкваВенд»" },
            new() { Name = "ООО «ТехноВенд»" },
            new() { Name = "ИП «МининВенд»" },
            new() { Name = "ООО «ГорячийНапиток»" },
            new() { Name = "АО «ФрэшФудВенд»" },
            new() { Name = "ООО «АйсВенд»" },
            new() { Name = "ЗАО «ПринтВенд»" },
        };
        context.Companies.AddRange(companies);
        context.SaveChanges();

        var modems = new List<Modem>();
        for (int i = 1; i <= 10; i++)
        {
            modems.Add(new Modem { SimNumber = $"SIM-{i:D4}", Imei = $"IMEI-{i:D8}" });
        }
        context.Modems.AddRange(modems);
        context.SaveChanges();

        var machines = new List<VendingMachine>
        {
            new() { Address = "г. Санкт-Петербург, Невский пр., д. 50, ТЦ «Галерея», 2-й этаж", Model = "VendCore X-200", Manufacturer = "ООО «ВендТех»", PaymentType = PaymentType.Card, TotalRevenue = 1250000, SerialNumber = "SC123456789", InventoryNumber = "INV-2025-001", ManufactureDate = new DateTime(2025, 5, 1), CommissioningDate = new DateTime(2025, 5, 10), AddedToSystemDate = new DateTime(2025, 5, 10), LastVerificationDate = new DateTime(2025, 6, 15), VerificationIntervalMonths = 6, ResourceHours = 2500, NextMaintenanceDate = new DateTime(2026, 8, 1), MaintenanceTimeHours = 4, Status = VendingMachineStatus.Working, Country = "Россия", InventoryDate = new DateTime(2025, 7, 20), LastVerifierUserId = 1, CompanyId = 1, ModemId = 1 },
            new() { Address = "Московская обл., г. Химки, ул. Московская, д. 15, офис 30", Model = "CoffeeMaster Pro 500", Manufacturer = "АО «КофеМаш»", PaymentType = PaymentType.Cash, TotalRevenue = 1250000, SerialNumber = "SN987654321", InventoryNumber = "INV-2025-002", ManufactureDate = new DateTime(2025, 6, 15), CommissioningDate = new DateTime(2025, 6, 20), AddedToSystemDate = new DateTime(2025, 6, 20), LastVerificationDate = new DateTime(2025, 7, 25), VerificationIntervalMonths = 12, ResourceHours = 1800, NextMaintenanceDate = new DateTime(2026, 9, 10), MaintenanceTimeHours = 8, Status = VendingMachineStatus.OutOfOrder, Country = "Китай", InventoryDate = new DateTime(2025, 8, 15), LastVerifierUserId = 2, CompanyId = 2, ModemId = 2 },
            new() { Address = "г. Казань, ул. Баумана, д. 20", Model = "SnackVend S-300", Manufacturer = "ЗАО «СнекВенд»", PaymentType = PaymentType.Both, TotalRevenue = 1250000, SerialNumber = "VCX200-001", InventoryNumber = "INV-2025-003", ManufactureDate = new DateTime(2025, 7, 20), CommissioningDate = new DateTime(2025, 7, 22), AddedToSystemDate = new DateTime(2025, 7, 22), LastVerificationDate = new DateTime(2025, 8, 5), VerificationIntervalMonths = 24, ResourceHours = 1801, NextMaintenanceDate = new DateTime(2026, 10, 20), MaintenanceTimeHours = 12, Status = VendingMachineStatus.UnderMaintenance, Country = "Германия", InventoryDate = new DateTime(2025, 9, 10), LastVerifierUserId = 3, CompanyId = 3, ModemId = 3 },
            new() { Address = "г. Екатеринбург, ул. Ленина, д. 50, холл бизнес-центра", Model = "AquaVend Water 2025", Manufacturer = "ООО «АкваВенд»", PaymentType = PaymentType.Card, TotalRevenue = 1250000, SerialNumber = "CM500-PRO-002", InventoryNumber = "INV-2025-004", ManufactureDate = new DateTime(2025, 8, 10), CommissioningDate = new DateTime(2025, 8, 15), AddedToSystemDate = new DateTime(2025, 8, 15), LastVerificationDate = new DateTime(2025, 9, 20), VerificationIntervalMonths = 18, ResourceHours = 1802, NextMaintenanceDate = new DateTime(2026, 11, 5), MaintenanceTimeHours = 6, Status = VendingMachineStatus.Working, Country = "Южная Корея", InventoryDate = new DateTime(2025, 9, 10), LastVerifierUserId = 4, CompanyId = 4, ModemId = 4 },
            new() { Address = "г. Новосибирск, Красный пр., д. 100, университетский кампус", Model = "VendoTech Elite 400", Manufacturer = "ООО «ТехноВенд»", PaymentType = PaymentType.Both, TotalRevenue = 1250000, SerialNumber = "SV300-SN003", InventoryNumber = "INV-2025-005", ManufactureDate = new DateTime(2025, 9, 25), CommissioningDate = new DateTime(2025, 9, 30), AddedToSystemDate = new DateTime(2025, 9, 30), LastVerificationDate = new DateTime(2025, 10, 1), VerificationIntervalMonths = 36, ResourceHours = 1803, NextMaintenanceDate = new DateTime(2026, 12, 15), MaintenanceTimeHours = 16, Status = VendingMachineStatus.UnderMaintenance, Country = "США", InventoryDate = new DateTime(2025, 11, 10), LastVerifierUserId = 5, CompanyId = 5, ModemId = 5 },
            new() { Address = "г. Сочи, Курортный пр., д. 70, отель «Морская звезда», по обедам", Model = "QuickBite Mini 100", Manufacturer = "ИП «МининВенд»", PaymentType = PaymentType.Cash, TotalRevenue = 1250000, SerialNumber = "AW2025-004", InventoryNumber = "INV-2025-006", ManufactureDate = new DateTime(2025, 10, 5), CommissioningDate = new DateTime(2025, 10, 10), AddedToSystemDate = new DateTime(2025, 10, 10), LastVerificationDate = new DateTime(2025, 11, 15), VerificationIntervalMonths = 12, ResourceHours = 1804, NextMaintenanceDate = new DateTime(2026, 3, 25), MaintenanceTimeHours = 10, Status = VendingMachineStatus.OutOfOrder, Country = "Италия", InventoryDate = new DateTime(2025, 12, 10), LastVerifierUserId = 6, CompanyId = 6, ModemId = 6 },
            new() { Address = "г. Нижний Новгород, ул. Большая Покровская, д. 40, торговый пассаж", Model = "HotDrink Station 600", Manufacturer = "ООО «ГорячийНапиток»", PaymentType = PaymentType.Card, TotalRevenue = 1250000, SerialNumber = "VT400-ELT-005", InventoryNumber = "INV-2025-007", ManufactureDate = new DateTime(2025, 11, 12), CommissioningDate = new DateTime(2025, 11, 15), AddedToSystemDate = new DateTime(2025, 11, 15), LastVerificationDate = new DateTime(2025, 12, 22), VerificationIntervalMonths = 6, ResourceHours = 1805, NextMaintenanceDate = new DateTime(2026, 3, 3), MaintenanceTimeHours = 3, Status = VendingMachineStatus.Working, Country = "Турция", InventoryDate = new DateTime(2025, 12, 10), LastVerifierUserId = 7, CompanyId = 7, ModemId = 7 },
            new() { Address = "г. Самара, ул. Молодогвардейская, д. 120, ТЦ «Мега»", Model = "FreshFood Vend 700", Manufacturer = "АО «ФрэшФудВенд»", PaymentType = PaymentType.Both, TotalRevenue = 1250000, SerialNumber = "QB100-MIN-006", InventoryNumber = "INV-2025-008", ManufactureDate = new DateTime(2025, 12, 18), CommissioningDate = new DateTime(2025, 12, 20), AddedToSystemDate = new DateTime(2025, 12, 20), LastVerificationDate = new DateTime(2026, 1, 5), VerificationIntervalMonths = 24, ResourceHours = 1806, NextMaintenanceDate = new DateTime(2026, 4, 12), MaintenanceTimeHours = 18, Status = VendingMachineStatus.UnderMaintenance, Country = "Япония", InventoryDate = new DateTime(2026, 1, 10), LastVerifierUserId = 8, CompanyId = 8, ModemId = 8 },
            new() { Address = "г. Ростов-на-Дону, ул. Садовая, д. 80, административное здание", Model = "IceCream Vend 250", Manufacturer = "ООО «АйсВенд»", PaymentType = PaymentType.Cash, TotalRevenue = 1250000, SerialNumber = "HD5600-007", InventoryNumber = "INV-2025-009", ManufactureDate = new DateTime(2026, 1, 3), CommissioningDate = new DateTime(2026, 1, 10), AddedToSystemDate = new DateTime(2026, 1, 10), LastVerificationDate = new DateTime(2026, 1, 12), VerificationIntervalMonths = 18, ResourceHours = 1807, NextMaintenanceDate = new DateTime(2026, 5, 22), MaintenanceTimeHours = 7, Status = VendingMachineStatus.OutOfOrder, Country = "Польша", InventoryDate = new DateTime(2026, 1, 13), LastVerifierUserId = 9, CompanyId = 9, ModemId = 9 },
            new() { Address = "г. Владивосток, ул. Светланская, д. 60, морской вокзал", Model = "Print&Go Kiosk 150", Manufacturer = "ЗАО «ПринтВенд»", PaymentType = PaymentType.Card, TotalRevenue = 1250000, SerialNumber = "FF700-VND-008", InventoryNumber = "INV-2025-010", ManufactureDate = new DateTime(2026, 1, 14), CommissioningDate = new DateTime(2026, 1, 20), AddedToSystemDate = new DateTime(2026, 1, 20), LastVerificationDate = new DateTime(2026, 1, 25), VerificationIntervalMonths = 12, ResourceHours = 1808, NextMaintenanceDate = new DateTime(2026, 7, 2), MaintenanceTimeHours = 14, Status = VendingMachineStatus.Working, Country = "Тайвань", InventoryDate = new DateTime(2026, 1, 22), LastVerifierUserId = 10, CompanyId = 10, ModemId = 10 },
        };
        context.VendingMachines.AddRange(machines);
        context.SaveChanges();

        var products = new List<Product>
        {
            new() { Name = "Кофе «Эспрессо»", Description = "Эспрессо из 100% арабики, без добавок. Объём: 250 мл", Price = 120, StockQuantity = 18, MinStock = 5, AvgDailySales = 3.5m },
            new() { Name = "Чипсы «Сыр & Лук»", Description = "Картофельные чипсы с ароматом сыра и лука. Без ГМО", Price = 95, StockQuantity = 25, MinStock = 8, AvgDailySales = 2.1m },
            new() { Name = "Вода минеральная негазированная", Description = "Природная минеральная вода. Без газа", Price = 60, StockQuantity = 40, MinStock = 10, AvgDailySales = 4.8m },
            new() { Name = "Шоколадный батончик «Ореховый восторг»", Description = "Молочный шоколад с цельным фундуком и карамельной начинкой", Price = 85, StockQuantity = 30, MinStock = 7, AvgDailySales = 1.9m },
            new() { Name = "Газированный напиток «Кола»", Description = "Газированный напиток со вкусом колы, с кофеином", Price = 75, StockQuantity = 22, MinStock = 6, AvgDailySales = 2.7m },
            new() { Name = "Смесь орехов «Классика»", Description = "Смесь миндаля, фундука и грецкого ореха, слегка подсоленная", Price = 150, StockQuantity = 15, MinStock = 4, AvgDailySales = 1.2m },
            new() { Name = "Леденцы «Мятные»", Description = "Мятные леденцы без сахара, с натуральным ароматизатором", Price = 45, StockQuantity = 50, MinStock = 12, AvgDailySales = 5.3m },
            new() { Name = "Попкорн «Сливочный»", Description = "Воздушный попкорн со сливочным маслом и солью", Price = 70, StockQuantity = 28, MinStock = 9, AvgDailySales = 1.8m },
            new() { Name = "Энергетический напиток «Turbo»", Description = "Энергетический напиток с таурином, кофеином и витаминами группы B", Price = 130, StockQuantity = 12, MinStock = 3, AvgDailySales = 2.4m },
        };
        context.Products.AddRange(products);
        context.SaveChanges();

        var sales = new List<Sale>
        {
            new() { VendingMachineId = 2, ProductId = 9, Quantity = 1, TotalAmount = 120, SaleDateTime = new DateTime(2026, 1, 22, 8, 15, 30), PaymentMethod = PaymentMethod.Card },
            new() { VendingMachineId = 5, ProductId = 2, Quantity = 3, TotalAmount = 285, SaleDateTime = new DateTime(2026, 1, 22, 10, 45, 12), PaymentMethod = PaymentMethod.Cash },
            new() { VendingMachineId = 9, ProductId = 6, Quantity = 2, TotalAmount = 120, SaleDateTime = new DateTime(2026, 1, 22, 12, 30, 45), PaymentMethod = PaymentMethod.QR },
            new() { VendingMachineId = 8, ProductId = 5, Quantity = 1, TotalAmount = 85, SaleDateTime = new DateTime(2026, 1, 22, 14, 20, 5), PaymentMethod = PaymentMethod.Card },
            new() { VendingMachineId = 6, ProductId = 7, Quantity = 4, TotalAmount = 300, SaleDateTime = new DateTime(2026, 1, 22, 16, 55, 22), PaymentMethod = PaymentMethod.Cash },
            new() { VendingMachineId = 1, ProductId = 1, Quantity = 1, TotalAmount = 150, SaleDateTime = new DateTime(2026, 1, 22, 18, 3, 17), PaymentMethod = PaymentMethod.QR },
            new() { VendingMachineId = 3, ProductId = 4, Quantity = 5, TotalAmount = 225, SaleDateTime = new DateTime(2026, 1, 22, 19, 40, 50), PaymentMethod = PaymentMethod.Card },
            new() { VendingMachineId = 10, ProductId = 2, Quantity = 2, TotalAmount = 140, SaleDateTime = new DateTime(2026, 1, 22, 21, 10, 33), PaymentMethod = PaymentMethod.Cash },
            new() { VendingMachineId = 4, ProductId = 8, Quantity = 1, TotalAmount = 130, SaleDateTime = new DateTime(2026, 1, 22, 22, 50, 47), PaymentMethod = PaymentMethod.QR },
            new() { VendingMachineId = 7, ProductId = 7, Quantity = 3, TotalAmount = 165, SaleDateTime = new DateTime(2026, 1, 22, 23, 59, 1), PaymentMethod = PaymentMethod.Card },
        };
        context.Sales.AddRange(sales);
        context.SaveChanges();

        var maintenances = new List<MaintenanceRecord>
        {
            new() { VendingMachineId = 3, MaintenanceDate = new DateTime(2026, 1, 22), Description = "Плановое ТО: очистка камер, проверка датчиков, смазка механизмов", Problems = "Загрязнение датчиков наличия товара, ложные срабатывания", PerformerUserId = 1 },
            new() { VendingMachineId = 2, MaintenanceDate = new DateTime(2026, 1, 21), Description = "Пополнение запасов: загружены 50 шт. воды, 30 шт. снеков", Problems = "Низкий уровень запасов: осталось 5 бутылок воды, 2 батончика", PerformerUserId = 2 },
            new() { VendingMachineId = 1, MaintenanceDate = new DateTime(2026, 1, 20), Description = "Замена вышедшего из строя дисплея управления", Problems = "Экран не реагирует на касания, вероятный обрыв шлейфа", PerformerUserId = 3 },
            new() { VendingMachineId = 7, MaintenanceDate = new DateTime(2026, 1, 19), Description = "Чистка системы подачи напитков, промывка трубок", Problems = "Протечка в системе подачи воды, износ уплотнителя", PerformerUserId = 4 },
            new() { VendingMachineId = 6, MaintenanceDate = new DateTime(2026, 1, 18), Description = "Обновление ПО до версии 2.1.5, перезагрузка системы", Problems = "Ошибка связи с платёжным терминалом (код 105)", PerformerUserId = 5 },
            new() { VendingMachineId = 5, MaintenanceDate = new DateTime(2026, 1, 17), Description = "Регулировка механизма выдачи товара, калибровка сенсоров", Problems = "Заедание механизма выдачи, скопление мусора в лотке", PerformerUserId = 6 },
            new() { VendingMachineId = 9, MaintenanceDate = new DateTime(2026, 1, 16), Description = "Замена аккумулятора резервного питания", Problems = "Разряд резервного аккумулятора ниже 20%", PerformerUserId = 7 },
            new() { VendingMachineId = 10, MaintenanceDate = new DateTime(2026, 1, 15), Description = "Пополнение монетного механизма, инкассация наличных", Problems = "Некорректное отображение цен на экране (сбой кэша)", PerformerUserId = 8 },
            new() { VendingMachineId = 8, MaintenanceDate = new DateTime(2026, 1, 14), Description = "Установка нового модуля безналичной оплаты", Problems = "Повреждение кабеля питания, оголение контактов", PerformerUserId = 9 },
            new() { VendingMachineId = 4, MaintenanceDate = new DateTime(2026, 1, 13), Description = "Проверка герметичности корпуса, устранение зазоров", Problems = "Повышенный шум вентилятора охлаждения, износ подшипников", PerformerUserId = 10 },
        };
        context.MaintenanceRecords.AddRange(maintenances);
        context.SaveChanges();

        var news = new List<News>
        {
            new() { Title = "Новая модель автоматов от КТ Vending", Content = "Представлена новая модель Vending X500.", PublishDate = new DateTime(2026, 1, 20) },
            new() { Title = "Получение сертификата РС 0593 4.0.1", Content = "Система успешно прошла сертификацию.", PublishDate = new DateTime(2026, 1, 18) },
            new() { Title = "Режим новой CRM-системы: КТ Shop", Content = "Запущена интеграция с CRM.", PublishDate = new DateTime(2026, 1, 15) },
        };
        context.News.AddRange(news);
        context.SaveChanges();
    }
}