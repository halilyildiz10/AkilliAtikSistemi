using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using AkilliAtikSistemi.Models;

namespace AkilliAtikSistemi.Services
{
    public class WasteSimulationService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly Random _random = new Random();

        public WasteSimulationService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // İlk açılışta veritabanının hazır olması için kısa bir süre bekle
            await Task.Delay(5000, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await SimulateSystemAsync();
                }
                catch (Exception ex)
                {
                    // Log the error but continue running
                    Console.WriteLine($"[WasteSimulationService] Hata: {ex.Message}");
                }

                // Simülasyon döngüsü (Her 15 saniyede bir çalışır)
                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
        }

        private async Task SimulateSystemAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AtikToplamaDbContext>();

            // ==========================================
            // 1. ÇÖP DOLMA SİMÜLASYONU
            // ==========================================
            var allContainers = await context.Konteynerlers.ToListAsync();
            foreach (var container in allContainers)
            {
                if (container.DolulukOrani < 100)
                {
                    // Konteynerler rastgele %0 ile %20 arasında dolar
                    int increase = _random.Next(0, 21);
                    container.DolulukOrani = (byte?)((container.DolulukOrani ?? 0) + increase);
                    if (container.DolulukOrani > 100)
                    {
                        container.DolulukOrani = 100;
                    }
                }
            }
            await context.SaveChangesAsync();


            // ==========================================
            // 2. OTOMATİK ŞOFÖR VE ROTA ATAMASI
            // ==========================================
            // Doluluğu %80 ve üzeri olan konteynerleri bul
            // Fakat halihazırda "Planlandı" durumunda bir rotanın içinde DEĞİLSE
            var activeRouteContainerIds = await context.RotaDetays
                .Include(rd => rd.Rota)
                .Where(rd => rd.Rota.Durum == "Planlandı")
                .Select(rd => rd.KonteynerId)
                .ToListAsync();

            var containersNeedingRoute = allContainers
                .Where(c => c.DolulukOrani >= 80 && !activeRouteContainerIds.Contains(c.KonteynerId))
                .ToList();

            if (containersNeedingRoute.Any())
            {
                var availableVehicles = await context.Araclars.Where(a => a.AktifMi == true).ToListAsync();
                var availableDrivers = await context.Personellers.Where(p => p.Rol == "Şoför").ToListAsync();

                if (availableVehicles.Any() && availableDrivers.Any())
                {
                    // Her rotaya maksimum 5 konteyner ata (Kapasite simülasyonu)
                    for (int i = 0; i < containersNeedingRoute.Count; i += 5)
                    {
                        var routeGroup = containersNeedingRoute.Skip(i).Take(5).ToList();
                        
                        var randomVehicle = availableVehicles[_random.Next(availableVehicles.Count)];
                        var randomDriver = availableDrivers[_random.Next(availableDrivers.Count)];

                        var newRoute = new Rotalar
                        {
                            AracId = randomVehicle.AracId,
                            PersonelId = randomDriver.PersonelId,
                            Tarih = DateOnly.FromDateTime(DateTime.Now),
                            Durum = "Planlandı"
                        };

                        context.Rotalars.Add(newRoute);
                        await context.SaveChangesAsync();

                        int sira = 1;
                        foreach (var container in routeGroup)
                        {
                            context.RotaDetays.Add(new RotaDetay
                            {
                                RotaId = newRoute.RotaId,
                                KonteynerId = container.KonteynerId,
                                ToplamaSirasi = sira++,
                                ToplandiMi = false
                            });
                        }
                        await context.SaveChangesAsync();
                        Console.WriteLine($"[Otomatik Rota] Yeni rota oluşturuldu. Şoför: {randomDriver.Ad} {randomDriver.Soyad}, Araç: {randomVehicle.Plaka}, Konteyner Sayısı: {routeGroup.Count}");
                    }
                }
            }


            // ==========================================
            // 3. ÇÖPLERİN ZAMANLA BOŞALTILMASI SİMÜLASYONU
            // ==========================================
            // Rastgele bir "Planlandı" rotasını seçip bitir
            var activeRoutes = await context.Rotalars
                .Include(r => r.RotaDetays)
                .ThenInclude(rd => rd.Konteyner)
                .Where(r => r.Durum == "Planlandı")
                .ToListAsync();

            // Her 15 saniyede çalışan bu döngüde %40 ihtimalle bir rotayı bitir (Gerçekçi bir boşaltma hızı)
            if (activeRoutes.Any() && _random.Next(0, 100) < 40)
            {
                var routeToComplete = activeRoutes[_random.Next(activeRoutes.Count)];
                routeToComplete.Durum = "Tamamlandı";

                foreach (var detail in routeToComplete.RotaDetays)
                {
                    detail.ToplandiMi = true;
                    if (detail.Konteyner != null)
                    {
                        detail.Konteyner.DolulukOrani = 0;
                        detail.Konteyner.SonBosaltilmaTarihi = DateTime.Now;
                    }
                }
                Console.WriteLine($"[Otomatik Boşaltma] Rota #{routeToComplete.RotaId} şoför tarafından tamamlandı. Çöpler sıfırlandı.");
                await context.SaveChangesAsync();
            }
        }
    }
}
