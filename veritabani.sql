IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE TABLE [Ilaclar] (
        [Id] int NOT NULL IDENTITY,
        [Barkod] nvarchar(max) NOT NULL,
        [Ad] nvarchar(max) NOT NULL,
        [EtkenMadde] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Ilaclar] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE TABLE [Kisiler] (
        [Id] int NOT NULL IDENTITY,
        [TCKimlik] nvarchar(450) NOT NULL,
        [Ad] nvarchar(max) NOT NULL,
        [Soyad] nvarchar(max) NOT NULL,
        [Telefon] nvarchar(max) NOT NULL,
        [DogumTarihi] datetime2 NOT NULL,
        [Discriminator] nvarchar(8) NOT NULL,
        [Unvan] nvarchar(max) NULL,
        [Brans] nvarchar(max) NULL,
        [OdaNo] nvarchar(max) NULL,
        [MuayeneUcreti] decimal(18,2) NULL,
        [KanGrubu] nvarchar(max) NULL,
        [Alerjiler] nvarchar(max) NULL,
        [KronikHastaliklar] nvarchar(max) NULL,
        [SigortaTuru] nvarchar(max) NULL,
        CONSTRAINT [PK_Kisiler] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE TABLE [Kullanicilar] (
        [Id] int NOT NULL IDENTITY,
        [KullaniciAdi] nvarchar(450) NOT NULL,
        [Sifre] nvarchar(max) NOT NULL,
        [Rol] int NOT NULL,
        [DoktorId] int NULL,
        CONSTRAINT [PK_Kullanicilar] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Kullanicilar_Kisiler_DoktorId] FOREIGN KEY ([DoktorId]) REFERENCES [Kisiler] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE TABLE [Randevular] (
        [Id] int NOT NULL IDENTITY,
        [HastaId] int NOT NULL,
        [DoktorId] int NOT NULL,
        [RandevuTarihi] datetime2 NOT NULL,
        [Sikayet] nvarchar(max) NULL,
        [Durum] int NOT NULL,
        CONSTRAINT [PK_Randevular] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Randevular_Kisiler_DoktorId] FOREIGN KEY ([DoktorId]) REFERENCES [Kisiler] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Randevular_Kisiler_HastaId] FOREIGN KEY ([HastaId]) REFERENCES [Kisiler] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE TABLE [Muayeneler] (
        [Id] int NOT NULL IDENTITY,
        [RandevuId] int NOT NULL,
        [TaniKodu] nvarchar(max) NOT NULL,
        [Teshis] nvarchar(max) NOT NULL,
        [DoktorNotu] nvarchar(max) NULL,
        [MuayeneTarihi] datetime2 NOT NULL,
        CONSTRAINT [PK_Muayeneler] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Muayeneler_Randevular_RandevuId] FOREIGN KEY ([RandevuId]) REFERENCES [Randevular] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE TABLE [Receteler] (
        [Id] int NOT NULL IDENTITY,
        [MuayeneId] int NOT NULL,
        [ReceteKodu] nvarchar(450) NOT NULL,
        [OlusturmaTarihi] datetime2 NOT NULL,
        [Aciklama] nvarchar(max) NULL,
        CONSTRAINT [PK_Receteler] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Receteler_Muayeneler_MuayeneId] FOREIGN KEY ([MuayeneId]) REFERENCES [Muayeneler] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE TABLE [ReceteDetaylari] (
        [Id] int NOT NULL IDENTITY,
        [ReceteId] int NOT NULL,
        [IlacId] int NOT NULL,
        [Doz] nvarchar(max) NOT NULL,
        [KullanimSekli] nvarchar(max) NOT NULL,
        [Adet] int NOT NULL,
        [SureGun] int NOT NULL,
        CONSTRAINT [PK_ReceteDetaylari] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ReceteDetaylari_Ilaclar_IlacId] FOREIGN KEY ([IlacId]) REFERENCES [Ilaclar] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ReceteDetaylari_Receteler_ReceteId] FOREIGN KEY ([ReceteId]) REFERENCES [Receteler] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Ad', N'Barkod', N'EtkenMadde') AND [object_id] = OBJECT_ID(N'[Ilaclar]'))
        SET IDENTITY_INSERT [Ilaclar] ON;
    EXEC(N'INSERT INTO [Ilaclar] ([Id], [Ad], [Barkod], [EtkenMadde])
    VALUES (1, N''Augmentin 1000 mg'', N''8699522090011'', N''Amoksisilin (Penisilin)''),
    (2, N''Parol 500 mg'', N''8699540010012'', N''Parasetamol''),
    (3, N''Nurofen 400 mg'', N''8699569090013'', N''İbuprofen''),
    (4, N''Coraspin 100 mg'', N''8699546010014'', N''Asetilsalisilik Asit (Aspirin)''),
    (5, N''Glucophage 1000 mg'', N''8699502090015'', N''Metformin'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Ad', N'Barkod', N'EtkenMadde') AND [object_id] = OBJECT_ID(N'[Ilaclar]'))
        SET IDENTITY_INSERT [Ilaclar] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Ad', N'Brans', N'Discriminator', N'DogumTarihi', N'MuayeneUcreti', N'OdaNo', N'Soyad', N'TCKimlik', N'Telefon', N'Unvan') AND [object_id] = OBJECT_ID(N'[Kisiler]'))
        SET IDENTITY_INSERT [Kisiler] ON;
    EXEC(N'INSERT INTO [Kisiler] ([Id], [Ad], [Brans], [Discriminator], [DogumTarihi], [MuayeneUcreti], [OdaNo], [Soyad], [TCKimlik], [Telefon], [Unvan])
    VALUES (1, N''Ahmet'', N''Kardiyoloji'', N''Doktor'', ''1975-04-12T00:00:00.0000000'', 1500.0, N''101'', N''Yılmaz'', N''10000000146'', N''05321112233'', N''Prof. Dr.''),
    (2, N''Ayşe'', N''Dahiliye'', N''Doktor'', ''1982-08-25T00:00:00.0000000'', 1200.0, N''102'', N''Kaya'', N''20000000246'', N''05332223344'', N''Uzm. Dr.''),
    (3, N''Mehmet'', N''Nöroloji'', N''Doktor'', ''1979-11-05T00:00:00.0000000'', 1400.0, N''201'', N''Demir'', N''30000000346'', N''05343334455'', N''Doç. Dr.'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Ad', N'Brans', N'Discriminator', N'DogumTarihi', N'MuayeneUcreti', N'OdaNo', N'Soyad', N'TCKimlik', N'Telefon', N'Unvan') AND [object_id] = OBJECT_ID(N'[Kisiler]'))
        SET IDENTITY_INSERT [Kisiler] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Ad', N'Alerjiler', N'Discriminator', N'DogumTarihi', N'KanGrubu', N'KronikHastaliklar', N'SigortaTuru', N'Soyad', N'TCKimlik', N'Telefon') AND [object_id] = OBJECT_ID(N'[Kisiler]'))
        SET IDENTITY_INSERT [Kisiler] ON;
    EXEC(N'INSERT INTO [Kisiler] ([Id], [Ad], [Alerjiler], [Discriminator], [DogumTarihi], [KanGrubu], [KronikHastaliklar], [SigortaTuru], [Soyad], [TCKimlik], [Telefon])
    VALUES (4, N''Zeynep'', N''Penisilin'', N''Hasta'', ''1990-03-18T00:00:00.0000000'', N''A Rh+'', N''Hipertansiyon'', N''SGK'', N''Arslan'', N''40000000446'', N''05414445566''),
    (5, N''Burak'', N''Penisilin, Aspirin'', N''Hasta'', ''1985-07-09T00:00:00.0000000'', N''0 Rh+'', N''Astım'', N''Özel Sigorta'', N''Çelik'', N''50000000546'', N''05425556677''),
    (6, N''Elif'', N''İbuprofen, Polen'', N''Hasta'', ''1994-12-22T00:00:00.0000000'', N''B Rh-'', N''Tip 2 Diyabet'', N''SGK'', N''Şahin'', N''60000000646'', N''05436667788'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Ad', N'Alerjiler', N'Discriminator', N'DogumTarihi', N'KanGrubu', N'KronikHastaliklar', N'SigortaTuru', N'Soyad', N'TCKimlik', N'Telefon') AND [object_id] = OBJECT_ID(N'[Kisiler]'))
        SET IDENTITY_INSERT [Kisiler] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DoktorId', N'KullaniciAdi', N'Rol', N'Sifre') AND [object_id] = OBJECT_ID(N'[Kullanicilar]'))
        SET IDENTITY_INSERT [Kullanicilar] ON;
    EXEC(N'INSERT INTO [Kullanicilar] ([Id], [DoktorId], [KullaniciAdi], [Rol], [Sifre])
    VALUES (1, NULL, N''admin'', 0, N''1234''),
    (2, NULL, N''sekreter'', 1, N''1234''),
    (3, 1, N''doktor'', 2, N''1234'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DoktorId', N'KullaniciAdi', N'Rol', N'Sifre') AND [object_id] = OBJECT_ID(N'[Kullanicilar]'))
        SET IDENTITY_INSERT [Kullanicilar] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Kisiler_TCKimlik] ON [Kisiler] ([TCKimlik]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Kullanicilar_DoktorId] ON [Kullanicilar] ([DoktorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Kullanicilar_KullaniciAdi] ON [Kullanicilar] ([KullaniciAdi]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Muayeneler_RandevuId] ON [Muayeneler] ([RandevuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Randevular_DoktorId] ON [Randevular] ([DoktorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Randevular_HastaId] ON [Randevular] ([HastaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReceteDetaylari_IlacId] ON [ReceteDetaylari] ([IlacId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReceteDetaylari_ReceteId] ON [ReceteDetaylari] ([ReceteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Receteler_MuayeneId] ON [Receteler] ([MuayeneId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Receteler_ReceteKodu] ON [Receteler] ([ReceteKodu]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216162617_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216162617_InitialCreate', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217090406_AddIslemLoglar'
)
BEGIN
    CREATE TABLE [IslemLoglar] (
        [Id] int NOT NULL IDENTITY,
        [KullaniciAdi] nvarchar(max) NOT NULL,
        [Rol] nvarchar(max) NOT NULL,
        [IslemTuru] nvarchar(max) NOT NULL,
        [Detay] nvarchar(max) NOT NULL,
        [Tarih] datetime2 NOT NULL,
        CONSTRAINT [PK_IslemLoglar] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217090406_AddIslemLoglar'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217090406_AddIslemLoglar', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218211742_AddDemoSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DoktorId', N'Durum', N'HastaId', N'RandevuTarihi', N'Sikayet') AND [object_id] = OBJECT_ID(N'[Randevular]'))
        SET IDENTITY_INSERT [Randevular] ON;
    EXEC(N'INSERT INTO [Randevular] ([Id], [DoktorId], [Durum], [HastaId], [RandevuTarihi], [Sikayet])
    VALUES (101, 1, 2, 4, ''2026-12-20T10:00:00.0000000'', N''Tansiyon yükselmesi ve baş ağrısı''),
    (102, 1, 0, 4, ''2026-12-21T10:00:00.0000000'', N''Kontrol muayenesi ve çarpıntı''),
    (103, 2, 0, 5, ''2026-12-21T11:00:00.0000000'', N''Nefes darlığı ve halsizlik''),
    (104, 3, 1, 6, ''2026-12-21T14:00:00.0000000'', N''Tekrarlayan migren atağı'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DoktorId', N'Durum', N'HastaId', N'RandevuTarihi', N'Sikayet') AND [object_id] = OBJECT_ID(N'[Randevular]'))
        SET IDENTITY_INSERT [Randevular] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218211742_AddDemoSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DoktorNotu', N'MuayeneTarihi', N'RandevuId', N'TaniKodu', N'Teshis') AND [object_id] = OBJECT_ID(N'[Muayeneler]'))
        SET IDENTITY_INSERT [Muayeneler] ON;
    EXEC(N'INSERT INTO [Muayeneler] ([Id], [DoktorNotu], [MuayeneTarihi], [RandevuId], [TaniKodu], [Teshis])
    VALUES (101, N''Tuz kısıtlaması ve günlük tansiyon takibi önerildi.'', ''2026-12-20T10:20:00.0000000'', 101, N''I10'', N''Esansiyel (primer) hipertansiyon'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DoktorNotu', N'MuayeneTarihi', N'RandevuId', N'TaniKodu', N'Teshis') AND [object_id] = OBJECT_ID(N'[Muayeneler]'))
        SET IDENTITY_INSERT [Muayeneler] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218211742_AddDemoSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Aciklama', N'MuayeneId', N'OlusturmaTarihi', N'ReceteKodu') AND [object_id] = OBJECT_ID(N'[Receteler]'))
        SET IDENTITY_INSERT [Receteler] ON;
    EXEC(N'INSERT INTO [Receteler] ([Id], [Aciklama], [MuayeneId], [OlusturmaTarihi], [ReceteKodu])
    VALUES (101, N''Baş ağrısı durumunda tok karnına alınacak.'', 101, ''2026-12-20T10:25:00.0000000'', N''RCT-20261220-DEMO01'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Aciklama', N'MuayeneId', N'OlusturmaTarihi', N'ReceteKodu') AND [object_id] = OBJECT_ID(N'[Receteler]'))
        SET IDENTITY_INSERT [Receteler] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218211742_AddDemoSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Adet', N'Doz', N'IlacId', N'KullanimSekli', N'ReceteId', N'SureGun') AND [object_id] = OBJECT_ID(N'[ReceteDetaylari]'))
        SET IDENTITY_INSERT [ReceteDetaylari] ON;
    EXEC(N'INSERT INTO [ReceteDetaylari] ([Id], [Adet], [Doz], [IlacId], [KullanimSekli], [ReceteId], [SureGun])
    VALUES (101, 1, N''2x1'', 2, N''Tok karnına'', 101, 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Adet', N'Doz', N'IlacId', N'KullanimSekli', N'ReceteId', N'SureGun') AND [object_id] = OBJECT_ID(N'[ReceteDetaylari]'))
        SET IDENTITY_INSERT [ReceteDetaylari] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218211742_AddDemoSeedData'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218211742_AddDemoSeedData', N'10.0.16');
END;

COMMIT;
GO

