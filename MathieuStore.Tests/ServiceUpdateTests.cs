using System;
using Xunit;

namespace MathieuStore.Tests
{
    // Локальная копия модели Service для изоляции тестов от Avalonia-зависимостей
    public class ServiceModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // Имитирует логику BtnSave_Click из EditServiceWindow
    public static class ServiceEditor
    {
        public static void ApplyEdit(ServiceModel service, string name, decimal price)
        {
            service.Name      = name;
            service.Price     = price;
            service.UpdatedAt = DateTime.UtcNow;
        }
    }

    public class ServiceUpdateTests
    {
        // UT-01: UpdatedAt обновляется при редактировании
        [Fact]
        public void UpdatedAt_IsSetToCurrentTime_WhenServiceIsEdited()
        {
            var service = new ServiceModel
            {
                Name      = "Старое название",
                Price     = 1000m,
                UpdatedAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };
            var before = DateTime.UtcNow;

            ServiceEditor.ApplyEdit(service, "Новое название", 1500m);

            Assert.True(service.UpdatedAt >= before,
                "UpdatedAt должен быть >= времени начала теста");
        }

        // UT-02: UpdatedAt отличается от CreatedAt после редактирования
        [Fact]
        public void UpdatedAt_DiffersFromCreatedAt_AfterEdit()
        {
            var created = new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            var service = new ServiceModel
            {
                Name      = "Услуга",
                Price     = 500m,
                CreatedAt = created,
                UpdatedAt = created
            };

            System.Threading.Thread.Sleep(10);
            ServiceEditor.ApplyEdit(service, "Услуга изменённая", 600m);

            Assert.NotEqual(service.CreatedAt, service.UpdatedAt);
        }

        // UT-03: UpdatedAt использует UTC
        [Fact]
        public void UpdatedAt_IsUtc_AfterEdit()
        {
            var service = new ServiceModel { Name = "Тест", Price = 100m };

            ServiceEditor.ApplyEdit(service, "Тест", 100m);

            Assert.Equal(DateTimeKind.Utc, service.UpdatedAt.Kind);
        }

        // UT-04: Повторное редактирование обновляет UpdatedAt снова
        [Fact]
        public void UpdatedAt_UpdatesAgain_OnSecondEdit()
        {
            var service = new ServiceModel { Name = "Услуга", Price = 100m };

            ServiceEditor.ApplyEdit(service, "Первое изменение", 200m);
            var firstUpdate = service.UpdatedAt;

            System.Threading.Thread.Sleep(15);
            ServiceEditor.ApplyEdit(service, "Второе изменение", 300m);

            Assert.True(service.UpdatedAt > firstUpdate,
                "Второй UpdatedAt должен быть позже первого");
        }

        // UT-05: UpdatedAt не изменяется если редактирование не вызвано
        [Fact]
        public void UpdatedAt_DoesNotChange_WhenEditNotCalled()
        {
            var original = new DateTime(2023, 6, 15, 12, 0, 0, DateTimeKind.Utc);
            var service = new ServiceModel
            {
                Name      = "Услуга",
                Price     = 100m,
                UpdatedAt = original
            };

            // ApplyEdit не вызывается
            Assert.Equal(original, service.UpdatedAt);
        }
    }
}
