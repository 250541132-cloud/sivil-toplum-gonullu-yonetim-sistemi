# İmeceHub - Sivil Toplum Derneği Gönüllü Yönetim Sistemi

Bir sivil toplum derneğinin gönüllülerini, etkinliklerini, görevlendirmelerini ve aidat takibini tek yerden yönetmesini sağlayan **Windows Forms masaüstü uygulamasıdır**. Yönetici, gönüllü üye ve resmi üye olmak üzere üç farklı rol vardır; her rol kendi menüsünü görür.

| | |
|---|---|
| **Öğrenci** | Esmanur Ulu |
| **Okul numarası** | 250541132 |
| **Ders** | Nesne Tabanlı Programlama (2. Sınıf) |
| **Öğretim elemanı** | Dr. Öğr. Üyesi Vahdettin Cem Baydoğan |
| **Proje türü** | Bireysel dönem projesi |

## Özellikler

**Yönetici**
- Gönüllü ve resmi üye ekleme, düzenleme, silme (kullanıcı adı ve parola tanımlama dahil)
- Resmi üyelik başvurularını onaylama
- Etkinlik ekleme, düzenleme, silme
- Üyeleri etkinliklere görevlendirme, görev ve gönüllülük saati girme
- **Yapay zeka destekli öneri:** seçilen etkinliğe en uygun üyeleri gerekçesiyle sıralar
- Aidat takibi: ödeme bildirimlerini onaylama veya reddetme
- Listeleri Excel ve PDF olarak dışa aktarma

**Gönüllü üye**
- Etkinliklere "Katılacağım / Katılmayacağım" yanıtı verme
- Görevlerim: yaklaşan ve tamamlanan etkinlikler, görev ve saat bilgisi
- Profilim: fotoğraf ekleme/kaldırma, iletişim bilgileri ve yetenekleri düzenleme
- Resmi üyeliğe başvurma

**Resmi üye**
- Gönüllü üyenin tüm özellikleri
- Aidatım: aylık aidat durumunu görme ve "Ödedim" bildirimi yapma
- Gönüllü üyeliğe geçiş

> Aidat sisteminde gerçek ödeme alınmaz. Ödeme dernek dışında yapılır; sistem yalnızca durumu tutar (Ödenmedi → Onay Bekliyor → Ödendi).

Ayrıca Ana Sayfa (özet kartlar), Biz Kimiz, Faaliyetlerimiz, Misyon & Vizyon ve İletişim sayfaları bulunur.

## Kullanılan teknolojiler

- **Dil / ortam:** C#, .NET 10, Visual Studio 2026, Windows Forms
- **Arayüz:** DevExpress WinForms (FluentDesignForm, AccordionControl, GridControl, LayoutControl, PictureEdit, TextEdit, DateEdit, TimeEdit, SpinEdit, ComboBoxEdit ve diğerleri; WXI teması)
- **Veritabanı:** SQLite (Microsoft Access kullanılmamıştır)
- **Veri erişimi:** Entity Framework Core 10
- **Yapay zeka:** Ollama ile yerelde çalışan `gemma3:4b` modeli (HTTP ile çağrılır)
- **Sürüm kontrolü:** Git ve GitHub

## Mimari ve OOP kavramları

Proje klasörleri katmanlı yapıyı yansıtır:

```
GonulluYonetim/
├── Entities/   Varlık sınıfları (Kisi, Gonullu, ResmiUye, Yonetici, Etkinlik, Katilim, Aidat, Hesap, Yetenek)
├── Data/       AppDbContext, IRepository<T> ve Repository<T>
├── Services/   İş kuralları (EtkinlikServisi, KatilimServisi, AidatServisi, UyelikServisi, Oturum, öneri servisleri)
├── Forms/      Arayüz (giriş, ana form, ekranlar ve pencereler)
└── Helpers/    Tema, Logo, Avatar, Parola, Disari
```

| Kavram | Kullanıldığı yer |
|---|---|
| Soyut sınıf ve kalıtım | `Kisi` → `Gonullu` → `ResmiUye`, `Kisi` → `Yonetici` |
| Çok biçimlilik | `Rol` özelliği (her alt sınıf kendi rolünü döndürür); `IOneriServisi` için `OllamaOneri` ve `KuralTabanliOneri` |
| Arayüz (interface) | `IRepository<T>`, `IOneriServisi` |
| Generic yapılar | `Repository<T>` |
| Kapsülleme | `Kisi.Ad/Soyad` ve `Katilim.Saat` doğrulamalı property'ler |
| Koleksiyonlar | `List<T>`, `ICollection<T>`, LINQ sorguları |
| İstisna yönetimi | Tüm ekranlarda `try/catch`, kullanıcıya anlamlı uyarılar |
| Katmanlı mimari | Arayüz → Servis → Repository/DbContext |

Güvenlik: parolalar düz metin olarak saklanmaz; her parola rastgele bir tuzla birlikte PBKDF2 (SHA-256, 100.000 tekrar) ile tek yönlü özetlenir. Giriş hatasında kullanıcı adının mı parolanın mı yanlış olduğu söylenmez ve art arda 3 hatalı denemeden sonra o kullanıcı adı 60 saniye kilitlenir (kilit program kapanınca sıfırlanır). Yapay zeka modeline ad, telefon veya e-posta gönderilmez; yalnızca üye numarası, yetenek ve toplam saat verilir.

## Veritabanı

Tablolar: `Gonulluler` (gönüllü ve resmi üye, tek tabloda ayırıcı sütunla), `Yoneticiler`, `Etkinlikler`, `Katilimlar` (gönüllü–etkinlik, görev ve saat), `Yetenekler` (gönüllülerle çoktan çoğa), `Hesaplar` (giriş bilgileri), `Aidatlar`.

Veritabanı dosyası (`gonullu.db`) ilk çalıştırmada otomatik oluşturulur ve örnek verilerle doldurulur.

## Kurulum ve çalıştırma

1. Visual Studio 2026'yı **.NET masaüstü geliştirme** iş yüküyle kur.
2. [devexpress.com/products/try](https://www.devexpress.com/products/try) adresinden DevExpress **Unified Component Installer**'ı indirip WinForms bileşenlerini (deneme sürümü) kur.
3. Depoyu klonla ve `GonulluYonetim.sln` dosyasını aç.
4. NuGet paketlerini geri yükle (Entity Framework Core SQLite paketleri otomatik inecektir).
5. **F5** ile çalıştır.

Deneme süresi dolarsa arayüzde ve dışa aktarılan belgelerde DevExpress "trial" filigranı görünür.

### Yapay zeka özelliği (isteğe bağlı)

1. [ollama.com/download](https://ollama.com/download) adresinden Ollama'yı kur.
2. Komut İstemi'nde `ollama run gemma3:4b` komutuyla modeli indir.
3. Uygulamada **Akıllı Öneri** ekranından bir etkinlik seçip **Öneri Al**'a bas.

Ollama çalışmıyorsa uygulama hata vermez; yedek olarak kural tabanlı öneri gösterir.

## Demo hesapları

| Rol | Kullanıcı adı | Parola |
|---|---|---|
| Yönetici | `admin` | `admin123` |
| Gönüllü üye | `gonullu` | `gonullu123` |
| Resmi üye | `uye` | `uye123` |
| Resmi üye (aidatı ödenmemiş) | `selin` | `selin123` |
| Gönüllü (cevap bekleyen etkinlikleri var) | `elif` | `elif123` |

Bu hesaplar yalnızca demo içindir.

## Demo verileri hakkında

Uygulamadaki kişi adları, adres, telefon ve e-posta bilgileri **temsilidir**, gerçek kişi veya kurumlara ait değildir. Örnek profil fotoğrafları, gerçek insanlara ait olmayan, yapay zeka ile üretilmiş görsellerdir ([thispersondoesnotexist.com](https://thispersondoesnotexist.com/)).

## Yapay zeka kullanımı

Projenin geliştirme sürecinde kod yazımı ve hata ayıklama için yapay zeka asistanından (Claude) yararlanılmıştır. Uygulamanın kendi yapay zeka özelliği, yukarıda anlatılan yerel modelle çalışan gönüllü öneri sistemidir.

## Ekran görüntüleri

| | |
|---|---|
| ![Giriş](docs/giris.png) | ![Ana sayfa](docs/ana-sayfa.png) |
| ![Gönüllüler](docs/gonulluler.png) | ![Etkinlikler](docs/etkinlikler.png) |
| ![Görevlendirme](docs/gorevlendirme.png) | ![Akıllı öneri](docs/akilli-oneri.png) |
| ![Aidat takibi](docs/aidat-takibi.png) | ![Profilim](docs/profilim.png) |

![Katılım sertifikası](docs/sertifika.png)
