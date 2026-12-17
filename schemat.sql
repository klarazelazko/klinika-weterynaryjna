-- Skrypt SQL, który Entity Framework wykonuje w SQL Server przy pierwszym uruchomieniu (EnsureCreated).
-- NIE trzeba go uruchamiać ręcznie. Służy do pokazania prowadzącemu struktury bazy.

CREATE TABLE [Gatunki] (
    [Id] int NOT NULL IDENTITY,
    [Nazwa] nvarchar(50) NOT NULL,
    [Opis] nvarchar(200) NULL,
    CONSTRAINT [PK_Gatunki] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Leki] (
    [Id] int NOT NULL IDENTITY,
    [Nazwa] nvarchar(100) NOT NULL,
    [SubstancjaCzynna] nvarchar(100) NULL,
    [Postac] nvarchar(50) NOT NULL,
    [CenaOpakowania] decimal(10,2) NOT NULL,
    CONSTRAINT [PK_Leki] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Uslugi] (
    [Id] int NOT NULL IDENTITY,
    [Nazwa] nvarchar(100) NOT NULL,
    [Opis] nvarchar(300) NULL,
    [Cena] decimal(10,2) NOT NULL,
    [CzasTrwaniaMinuty] int NOT NULL,
    CONSTRAINT [PK_Uslugi] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Weterynarze] (
    [Id] int NOT NULL IDENTITY,
    [Imie] nvarchar(50) NOT NULL,
    [Nazwisko] nvarchar(80) NOT NULL,
    [Specjalizacja] nvarchar(80) NOT NULL,
    [NumerPwz] nvarchar(20) NOT NULL,
    [Telefon] nvarchar(20) NULL,
    [CzyAktywny] bit NOT NULL,
    CONSTRAINT [PK_Weterynarze] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Wlasciciele] (
    [Id] int NOT NULL IDENTITY,
    [Imie] nvarchar(50) NOT NULL,
    [Nazwisko] nvarchar(80) NOT NULL,
    [Telefon] nvarchar(20) NOT NULL,
    [Email] nvarchar(100) NULL,
    [Adres] nvarchar(200) NULL,
    [DataRejestracji] datetime2 NOT NULL,
    CONSTRAINT [PK_Wlasciciele] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Zwierzeta] (
    [Id] int NOT NULL IDENTITY,
    [Imie] nvarchar(50) NOT NULL,
    [DataUrodzenia] datetime2 NULL,
    [Plec] nvarchar(10) NOT NULL,
    [MasaKg] float NULL,
    [NumerChipa] nvarchar(20) NULL,
    [WlascicielId] int NOT NULL,
    [GatunekId] int NOT NULL,
    CONSTRAINT [PK_Zwierzeta] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Zwierzeta_Gatunki_GatunekId] FOREIGN KEY ([GatunekId]) REFERENCES [Gatunki] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Zwierzeta_Wlasciciele_WlascicielId] FOREIGN KEY ([WlascicielId]) REFERENCES [Wlasciciele] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Wizyty] (
    [Id] int NOT NULL IDENTITY,
    [DataWizyty] datetime2 NOT NULL,
    [Powod] nvarchar(200) NOT NULL,
    [Rozpoznanie] nvarchar(500) NULL,
    [Status] nvarchar(max) NOT NULL,
    [ZwierzeId] int NOT NULL,
    [WeterynarzId] int NOT NULL,
    CONSTRAINT [PK_Wizyty] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Wizyty_Weterynarze_WeterynarzId] FOREIGN KEY ([WeterynarzId]) REFERENCES [Weterynarze] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Wizyty_Zwierzeta_ZwierzeId] FOREIGN KEY ([ZwierzeId]) REFERENCES [Zwierzeta] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [PozycjeWizyt] (
    [Id] int NOT NULL IDENTITY,
    [WizytaId] int NOT NULL,
    [UslugaId] int NOT NULL,
    [Ilosc] int NOT NULL,
    [CenaJednostkowa] decimal(10,2) NOT NULL,
    CONSTRAINT [PK_PozycjeWizyt] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PozycjeWizyt_Uslugi_UslugaId] FOREIGN KEY ([UslugaId]) REFERENCES [Uslugi] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PozycjeWizyt_Wizyty_WizytaId] FOREIGN KEY ([WizytaId]) REFERENCES [Wizyty] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Recepty] (
    [Id] int NOT NULL IDENTITY,
    [WizytaId] int NOT NULL,
    [LekId] int NOT NULL,
    [Dawkowanie] nvarchar(200) NOT NULL,
    [IloscOpakowan] int NOT NULL,
    CONSTRAINT [PK_Recepty] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Recepty_Leki_LekId] FOREIGN KEY ([LekId]) REFERENCES [Leki] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Recepty_Wizyty_WizytaId] FOREIGN KEY ([WizytaId]) REFERENCES [Wizyty] ([Id]) ON DELETE CASCADE
);
GO


CREATE UNIQUE INDEX [IX_Gatunki_Nazwa] ON [Gatunki] ([Nazwa]);
GO


CREATE INDEX [IX_PozycjeWizyt_UslugaId] ON [PozycjeWizyt] ([UslugaId]);
GO


CREATE INDEX [IX_PozycjeWizyt_WizytaId] ON [PozycjeWizyt] ([WizytaId]);
GO


CREATE INDEX [IX_Recepty_LekId] ON [Recepty] ([LekId]);
GO


CREATE INDEX [IX_Recepty_WizytaId] ON [Recepty] ([WizytaId]);
GO


CREATE UNIQUE INDEX [IX_Weterynarze_NumerPwz] ON [Weterynarze] ([NumerPwz]);
GO


CREATE INDEX [IX_Wizyty_WeterynarzId] ON [Wizyty] ([WeterynarzId]);
GO


CREATE INDEX [IX_Wizyty_ZwierzeId] ON [Wizyty] ([ZwierzeId]);
GO


CREATE INDEX [IX_Zwierzeta_GatunekId] ON [Zwierzeta] ([GatunekId]);
GO


CREATE INDEX [IX_Zwierzeta_WlascicielId] ON [Zwierzeta] ([WlascicielId]);
GO


