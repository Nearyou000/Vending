using System;
using System.Collections.Generic;
using System.Text;

namespace Vending.Core.Enums
{
    public enum VendingMachineStatus
    {
        Working,           // Работает
        OutOfOrder,        // Вышел из строя
        UnderMaintenance   // В ремонте/на обслуживании
    }

    public enum PaymentType
    {
        Cash,              // Наличные
        Card,              // Карта
        Both               // Два вида оплаты
    }

    public enum PaymentMethod
    {
        Cash,              // Наличные
        Card,              // Карта
        QR                 // QR-код
    }

    public enum UserRole
    {
        Admin,             // Администратор
        Operator,          // Оператор
        Engineer           // Инженер
    }

    public enum NotificationType
    {
        Critical,          // Критическая ошибка
        Warning,           // Предупреждение
        Info               // Информационное
    }
}
