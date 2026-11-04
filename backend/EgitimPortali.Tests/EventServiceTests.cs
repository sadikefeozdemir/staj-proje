using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using EgitimPortali.Core;
using EgitimPortali.API.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace EgitimPortali.Tests
{
    public class EventServiceTests
    {
        private readonly ITestOutputHelper _output;

        public EventServiceTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task EtkinlikAramaTesti()
        {
            var repository = new EventRepository();
            var logger = NullLogger<EventService>.Instance;
            var service = new EventService(repository, logger);

            var sonuc = await service.TumEtkinlikleriGetirAsync(
                search: "Git", categoryId: null, fromDate: null, toDate: null,
                sortBy: "date", sortOrder: "asc", page: 1, pageSize: 10);

            _output.WriteLine($"Toplam {sonuc.TotalRecords} etkinlik bulundu.");
            _output.WriteLine("--- Listelenen Etkinlikler ---");
            foreach (var etkinlik in sonuc.Data)
            {
                _output.WriteLine($"Başlık: {etkinlik.Title} | Kategori ID: {etkinlik.Id}");
            }

            Assert.NotNull(sonuc);
            Assert.Equal(1, sonuc.TotalRecords);
            Assert.Contains("Git", sonuc.Data[0].Title);
        }
    }
}