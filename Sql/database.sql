

DROP DATABASE IF EXISTS CarRentalSystem;
CREATE DATABASE CarRentalSystem
  
USE CarRentalSystem;

-- (statusi, tipovi, uloge, dozvole)

CREATE TABLE Roles (
    Id              AUTO_INCREMENT PRIMARY KEY,
    Name            VARCHAR(50) NOT NULL,
    Code            VARCHAR(50) NOT NULL UNIQUE,
    Description     VARCHAR(255),
    IsSystem        TINYINT(1) NOT NULL DEFAULT 1
) 

CREATE TABLE Permissions (
    Id              AUTO_INCREMENT PRIMARY KEY,
    Name            VARCHAR(100) NOT NULL,
    Code            VARCHAR(100) NOT NULL UNIQUE,
    Description     VARCHAR(255)
) 

CREATE TABLE RolePermissions (
    RoleId          INT NOT NULL,
    PermissionId    INT NOT NULL,
    PRIMARY KEY(RoleId, PermissionId),
    CONSTRAINT FK_RolePermissions_Role
        FOREIGN KEY(RoleId) REFERENCES Roles(Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_RolePermissions_Permission
        FOREIGN KEY(PermissionId) REFERENCES Permissions(Id)
        ON DELETE CASCADE
) 

CREATE TABLE VehicleStatus (
    Id          AUTO_INCREMENT PRIMARY KEY,
    Name        VARCHAR(50) NOT NULL,
    Code        VARCHAR(50) NOT NULL UNIQUE,
    Description VARCHAR(255)
) 

CREATE TABLE BookingStatus (
    Id          AUTO_INCREMENT PRIMARY KEY,
    Name        VARCHAR(50) NOT NULL,
    Code        VARCHAR(50) NOT NULL UNIQUE,
    Description VARCHAR(255)
) 

CREATE TABLE NotificationTypes (
    Id          AUTO_INCREMENT PRIMARY KEY,
    Name        VARCHAR(50) NOT NULL,
    Code        VARCHAR(50) NOT NULL UNIQUE,
    Description VARCHAR(255)
) 

--  TABLICE LOKACIJE, KORISNICI, KLIJENTI, VOZILA

CREATE TABLE Locations (
    Id          AUTO_INCREMENT PRIMARY KEY,
    Name        VARCHAR(100) NOT NULL,
    Address     VARCHAR(200) NOT NULL,
    City        VARCHAR(100) NOT NULL,
    PostalCode  VARCHAR(10) NOT NULL,
    Phone       VARCHAR(30),
    IsActive    TINYINT(1) NOT NULL DEFAULT 1
) 

CREATE TABLE Users (
    Id              AUTO_INCREMENT PRIMARY KEY,
    FirstName       VARCHAR(100) NOT NULL,
    LastName        VARCHAR(100) NOT NULL,
    OIB             CHAR(11) NOT NULL,
    Address         VARCHAR(200) NOT NULL,
    City            VARCHAR(100) NOT NULL,
    PostalCode      VARCHAR(10) NOT NULL,
    Phone           VARCHAR(30),
    Email           VARCHAR(150) NOT NULL,
    Username        VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash    VARCHAR(255) NOT NULL,
    RoleId          INT NOT NULL,
    IsActive        TINYINT(1) NOT NULL DEFAULT 1,
    IsDriver        TINYINT(1) NOT NULL DEFAULT 0,
    CurrentStatus   VARCHAR(50) DEFAULT 'Dostupan', -- Dostupan, Na putu, Na godišnjem...
    CreatedAt       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    LastLoginAt     DATETIME NULL,
    Notes           VARCHAR(500),
    CONSTRAINT UQ_Users_OIB UNIQUE (OIB),
    CONSTRAINT FK_Users_Role FOREIGN KEY(RoleId) REFERENCES Roles(Id)
)

CREATE TABLE Customers (
    Id                      AUTO_INCREMENT PRIMARY KEY,
    IsCompany               TINYINT(1) NOT NULL DEFAULT 0,
    FirstName               VARCHAR(100),
    LastName                VARCHAR(100),
    CompanyName             VARCHAR(200),
    OIB                     CHAR(11),
    Address                 VARCHAR(200) NOT NULL,
    City                    VARCHAR(100) NOT NULL,
    PostalCode              VARCHAR(10) NOT NULL,
    Country                 VARCHAR(100) NOT NULL DEFAULT 'Hrvatska',
    Phone                   VARCHAR(30),
    Email                   VARCHAR(150),
    DriverLicenseNumber     VARCHAR(50),
    DriverLicenseExpiry     DATE,
    ContactPerson           VARCHAR(150),
    Note                    VARCHAR(500),
    IsActive                TINYINT(1) NOT NULL DEFAULT 1
) 

CREATE TABLE Cars (
    Id                      IAUTO_INCREMENT PRIMARY KEY,
    Make                    VARCHAR(100) NOT NULL,
    Model                   VARCHAR(100) NOT NULL,
    Year                    INT NOT NULL,
    RegistrationNumber      VARCHAR(20) NOT NULL,
    VIN                     VARCHAR(50),
    Color                   VARCHAR(50),
    DailyRate               DECIMAL(10,2) NOT NULL,
    StatusId                INT NOT NULL,
    CurrentMileage          INT NOT NULL DEFAULT 0,
    FuelType                VARCHAR(50) NOT NULL,
    TransmissionType        VARCHAR(50) NOT NULL,
    Seats                   INT NOT NULL,
    Doors                   INT NOT NULL,
    LocationId              INT NOT NULL,
    ImageFileName           VARCHAR(255),
    RegistrationExpiryDate  DATE NOT NULL,
    InsuranceExpiryDate     DATE,
    TechnicalInspectionDate DATE,
    IsActive                TINYINT(1) NOT NULL DEFAULT 1,
    CreatedAt               DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Notes                   VARCHAR(500),
    CONSTRAINT UQ_Cars_Registration UNIQUE (RegistrationNumber),
    CONSTRAINT FK_Cars_Status FOREIGN KEY(StatusId) REFERENCES VehicleStatus(Id),
    CONSTRAINT FK_Cars_Location FOREIGN KEY(LocationId) REFERENCES Locations(Id)
)

--  TABLICE REZERVACIJA / NAJMA I INSPEKCIJA

CREATE TABLE Bookings (
    Id                      INT AUTO_INCREMENT PRIMARY KEY,
    CarId                   INT NOT NULL,
    CustomerId              INT NOT NULL,
    PickUpLocationId        INT NOT NULL,
    DropOffLocationId       INT NOT NULL,
    BookingStatusId         INT NOT NULL,
    DriverUserId            INT NULL,          -- naš vozač koji dostavlja vozilo (ako postoji)
    CreatedByUserId         INT NOT NULL,      -- zaposlenik koji je unio rezervaciju
    StartDate               DATETIME NOT NULL,
    EndDate                 DATETIME NOT NULL,
    PlannedReturnDate       DATETIME NOT NULL,
    ActualReturnDate        DATETIME NULL,
    DailyRate               DECIMAL(10,2) NOT NULL,
    TotalPrice              DECIMAL(10,2) NOT NULL,
    DiscountPercent         DECIMAL(5,2) DEFAULT 0,
    Notes                   VARCHAR(500),
    CreatedAt               DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CancelReason            VARCHAR(500),
    CONSTRAINT FK_Bookings_Car FOREIGN KEY(CarId) REFERENCES Cars(Id),
    CONSTRAINT FK_Bookings_Customer FOREIGN KEY(CustomerId) REFERENCES Customers(Id),
    CONSTRAINT FK_Bookings_PickupLocation FOREIGN KEY(PickUpLocationId) REFERENCES Locations(Id),
    CONSTRAINT FK_Bookings_DropoffLocation FOREIGN KEY(DropOffLocationId) REFERENCES Locations(Id),
    CONSTRAINT FK_Bookings_Status FOREIGN KEY(BookingStatusId) REFERENCES BookingStatus(Id),
    CONSTRAINT FK_Bookings_Driver FOREIGN KEY(DriverUserId) REFERENCES Users(Id),
    CONSTRAINT FK_Bookings_CreatedBy FOREIGN KEY(CreatedByUserId) REFERENCES Users(Id)
) ENGINE=InnoDB;

CREATE TABLE registrations (
    id INT AUTO_INCREMENT PRIMARY KEY,
    carId INT NOT NULL,
    registrationDate DATE NOT NULL,
    expirationDate DATE NOT NULL,
    insuranceNumber VARCHAR(50),
    cost DECIMAL(10,2),
    comment TEXT,
    FOREIGN KEY (carId) REFERENCES cars(id)
);

-- Definicije stavki check-liste (ulje, gume, karoserija...)
CREATE TABLE CheckItems (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    Name        VARCHAR(100) NOT NULL,
    Description VARCHAR(255),
    IsActive    TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB;

CREATE TABLE vehicle_inspections (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    CarId INT NOT NULL,
    BookingId INT,
    EmployeeId INT NOT NULL,
    InspectionType ENUM('PreRent', 'PostRent') NOT NULL,
    InspectionDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Odometer INT NOT NULL,
    FuelLevel DECIMAL(5,2) NOT NULL,
    InteriorCleanliness VARCHAR(100),
    ExteriorCondition VARCHAR(100),
    TechnicalStatus VARCHAR(100),
    Notes TEXT,
    FOREIGN KEY (carId) REFERENCES cars(id),
    FOREIGN KEY (bookingId) REFERENCES bookings(id),
    FOREIGN KEY (employeeId) REFERENCES users(id)
);

CREATE OR REPLACE VIEW vw_vehicle_stats AS
SELECT
    COUNT(*) AS TotalVehicles,
    SUM(CASE WHEN Status = 'Slobodno' THEN 1 ELSE 0 END) AS FreeVehicles,
    SUM(CASE WHEN Status = 'Zauzeto' THEN 1 ELSE 0 END) AS BusyVehicles,
    SUM(CASE WHEN Status = 'Servis' THEN 1 ELSE 0 END) AS ServiceVehicles,
    SUM(CASE WHEN Status = 'Kvar' THEN 1 ELSE 0 END) AS BrokenVehicles
FROM Vehicles;

CREATE OR REPLACE VIEW vw_active_rents AS
SELECT COUNT(*) AS ActiveRents
FROM Rents
WHERE ReturnDate IS NULL;

CREATE OR REPLACE VIEW vw_employee_count AS
SELECT COUNT(*) AS EmployeeCount FROM Users;

CREATE OR REPLACE VIEW vw_upcoming_registrations AS
SELECT 
    VehicleId,
    PlateNumber,
    Model,
    RegistrationDate
FROM Vehicles
WHERE RegistrationDate BETWEEN CURRENT_DATE()
AND DATE_ADD(CURRENT_DATE(), INTERVAL 21 DAY);



-- Pojedinačne stavke check-liste za svaki pregled
CREATE TABLE VehicleChecks (
    Id                  INT AUTO_INCREMENT PRIMARY KEY,
    InspectionId        INT NOT NULL,
    CheckItemId         INT NOT NULL,
    IsOk                TINYINT(1) NOT NULL,
    Notes               VARCHAR(500),
    CONSTRAINT FK_VehicleChecks_Inspection
        FOREIGN KEY(InspectionId) REFERENCES VehicleInspections(Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_VehicleChecks_CheckItem
        FOREIGN KEY(CheckItemId) REFERENCES CheckItems(Id)
) ENGINE=InnoDB;

--  NOTIFIKACIJE

CREATE TABLE Notifications (
    Id                  INT AUTO_INCREMENT PRIMARY KEY,
    Title               VARCHAR(200) NOT NULL,
    Message             VARCHAR(1000) NOT NULL,
    NotificationTypeId  INT NOT NULL,
    RelatedCarId        INT NULL,
    RelatedBookingId    INT NULL,
    RelatedUserId       INT NULL,
    CreatedAt           DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CreatedByUserId     INT NULL,
    CONSTRAINT FK_Notifications_Type
        FOREIGN KEY(NotificationTypeId) REFERENCES NotificationTypes(Id),
    CONSTRAINT FK_Notifications_Car
        FOREIGN KEY(RelatedCarId) REFERENCES Cars(Id),
    CONSTRAINT FK_Notifications_Booking
        FOREIGN KEY(RelatedBookingId) REFERENCES Bookings(Id),
    CONSTRAINT FK_Notifications_User
        FOREIGN KEY(RelatedUserId) REFERENCES Users(Id),
    CONSTRAINT FK_Notifications_CreatedBy
        FOREIGN KEY(CreatedByUserId) REFERENCES Users(Id)
) ENGINE=InnoDB;

-- Notifikacije po korisniku (tko je pročitao)
CREATE TABLE UserNotifications (
    Id              INT AUTO_INCREMENT PRIMARY KEY,
    NotificationId  INT NOT NULL,
    UserId          INT NOT NULL,
    IsRead          TINYINT(1) NOT NULL DEFAULT 0,
    ReadAt          DATETIME NULL,
    CONSTRAINT FK_UserNotifications_Notification
        FOREIGN KEY(NotificationId) REFERENCES Notifications(Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_UserNotifications_User
        FOREIGN KEY(UserId) REFERENCES Users(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

--  POČETNI PODACI (seed)

-- Uloge
INSERT INTO Roles (Name, Code, Description, IsSystem) VALUES
('Super administrator', 'SUPERADMIN', 'Vlasnik sustava, pune ovlasti.', 1),
('Administrator',      'ADMIN',      'Voditelj poslovnice / sustava.', 1),
('Zaposlenik',         'USER',       'Obični korisnik – radnik.', 1);

-- Dozvole
INSERT INTO Permissions (Name, Code, Description) VALUES
('Upravljanje korisnicima',      'MANAGE_USERS',       'Dodavanje, uređivanje i brisanje zaposlenika.'),
('Upravljanje vozilima',         'MANAGE_VEHICLES',    'Dodavanje, uređivanje i brisanje vozila.'),
('Upravljanje rezervacijama',   'MANAGE_BOOKINGS',    'Kreiranje i izmjena rezervacija.'),
('Pregled izvještaja',          'VIEW_REPORTS',       'Pregled PDF i ostalih izvještaja.'),
('Pregledi vozila',             'PERFORM_INSPECTIONS','Unos pregleda vozila prije/poslije najma.'),
('Pregled notifikacija',        'VIEW_NOTIFICATIONS', 'Pregled sistemskih notifikacija.');

-- Mapiranje dozvola na uloge
-- SuperAdmin ima sve
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT 1 AS RoleId, Id AS PermissionId FROM Permissions;

-- Admin ima većinu, ali npr. ne upravlja korisnicima (to je opcionalno – ovdje mu dajemo sve osim MANAGE_USERS)
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT 2 AS RoleId, Id FROM Permissions WHERE Code <> 'MANAGE_USERS';

-- User – samo rezervacije, pregledi vozila i notifikacije
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT 3 AS RoleId, Id FROM Permissions
WHERE Code IN ('MANAGE_BOOKINGS','PERFORM_INSPECTIONS','VIEW_NOTIFICATIONS');

-- Statusi vozila
INSERT INTO VehicleStatus (Name, Code, Description) VALUES
('Dostupno',     'AVAILABLE',   'Vozilo je slobodno za najam.'),
('U najmu',      'RENTED',      'Trenutno iznajmljeno.'),
('Servis',       'SERVICE',     'Vozilo je na servisu.'),
('Oštećeno',     'DAMAGED',     'Vozilo je oštećeno i nije dostupno.'),
('Neaktivno',    'INACTIVE',    'Vozilo je povučeno iz voznog parka.');

-- Statusi rezervacije
INSERT INTO BookingStatus (Name, Code, Description) VALUES
('Rezervirano',   'RESERVED',    'Rezervacija je potvrđena i čeka preuzimanje.'),
('U tijeku',      'IN_PROGRESS', 'Vozilo je preuzeto, najam traje.'),
('Završeno',      'COMPLETED',   'Najam je završen, vozilo vraćeno.'),
('Otkazano',      'CANCELED',    'Rezervacija je otkazana.'),
('No show',       'NO_SHOW',     'Klijent se nije pojavio.');

-- Tipovi notifikacija
INSERT INTO NotificationTypes (Name, Code, Description) VALUES
('Registracija vozila',  'VEHICLE_REGISTRATION', 'Registracija vozila istječe.'),
('Servis vozila',        'VEHICLE_SERVICE',      'Planirani servis vozila.'),
('Početak najma',        'BOOKING_START',        'Danas započinje najam.'),
('Završetak najma',      'BOOKING_END',          'Danas završava najam.'),
('Oštećenje vozila',     'VEHICLE_DAMAGE',       'Prijavljeno oštećenje vozila.'),
('Opća obavijest',       'GENERAL',              'Opće sistemske obavijesti.');

-- Lokacije
INSERT INTO Locations (Name, Address, City, PostalCode, Phone, IsActive) VALUES
('Zagreb - Sjedište',  'Savska cesta 100',  'Zagreb', '10000', '01 6000 111', 1),
('Split - Poslovnica', 'Poljička cesta 25', 'Split',  '21000', '021 300 222', 1),
('Rijeka - Poslovnica','Zvonimirova 12',    'Rijeka', '51000', '051 400 333', 1);

-- Zaposlenici (lozinke su "hashovi" primjera – u aplikaciji koristiš prave hash funkcije)
INSERT INTO Users
(FirstName, LastName, OIB, Address, City, PostalCode, Phone, Email, Username, PasswordHash,
 RoleId, IsActive, IsDriver, CurrentStatus, Notes)
VALUES
('Ivan',  'Horvat',   '12345678901', 'Savska 10',      'Zagreb', '10000', '091 111 1111', 'ivan.horvat@firma.hr',
 'superadmin', 'HASH_LOZINKE_SUPERADMIN', 1, 1, 0, 'Dostupan', 'Vlasnik tvrtke - super admin.'),
('Ana',   'Kovačić',  '23456789012', 'Poljička 50',    'Split',  '21000', '091 222 2222', 'ana.kovacic@firma.hr',
 'admin1',      'HASH_LOZINKE_ADMIN1',     2, 1, 0, 'Dostupan', 'Voditelj poslovnice Zagreb.'),
('Marko', 'Babić',    '34567890123', 'Zvonimirova 20', 'Rijeka', '51000', '091 333 3333', 'marko.babic@firma.hr',
 'admin2',      'HASH_LOZINKE_ADMIN2',     2, 1, 0, 'Dostupan', 'Voditelj poslovnice Rijeka.'),
('Petra', 'Novak',    '45678901234', 'Ilica 150',      'Zagreb', '10000', '091 444 4444', 'petra.novak@firma.hr',
 'petra',       'HASH_LOZINKE_PETRA',      3, 1, 1, 'Dostupan', 'Vozač - preuzimanje i dostava vozila.'),
('Luka',  'Marić',    '56789012345', 'Mejaška 30',     'Split',  '21000', '091 555 5555', 'luka.maric@firma.hr',
 'luka',        'HASH_LOZINKE_LUKA',       3, 1, 1, 'Na putu', 'Vozač - trenutno na putu.'),
('Maja',  'Jurić',    '67890123456', 'Kumičićeva 5',   'Rijeka', '51000', '091 666 6666', 'maja.juric@firma.hr',
 'maja',        'HASH_LOZINKE_MAJA',       3, 1, 0, 'Dostupan', 'Front office - rad s klijentima.');

-- Klijenti
INSERT INTO Customers
(IsCompany, FirstName, LastName, CompanyName, OIB, Address, City, PostalCode, Country,
 Phone, Email, DriverLicenseNumber, DriverLicenseExpiry, ContactPerson, Note, IsActive)
VALUES
(0, 'Tomislav', 'Perić', NULL, '78901234567',
 'Ulica grada Vukovara 50', 'Zagreb', '10000', 'Hrvatska',
 '091 700 7000', 'tomislav.peric@gmail.com', 'ZG1234567', '2027-05-10', NULL, 'Čest klijent - poslovna putovanja.', 1),

(0, 'Ivana', 'Šimić', NULL, '89012345678',
 'Put Brodarice 8', 'Split', '21000', 'Hrvatska',
 '091 800 8000', 'ivana.simic@gmail.com', 'ST7654321', '2026-11-20', NULL, 'Preferira automatik i premium modele.', 1),

(1, NULL, NULL, 'TechSolutions d.o.o.', '90123456789',
 'Radnička cesta 180', 'Zagreb', '10000', 'Hrvatska',
 '01 555 0000', 'info@techsolutions.hr', NULL, NULL,
 'Hrvoje Kralj', 'Najam za službena vozila - ugovoreni popust.', 1);

-- Audi vozila (slike: a3.png, a6.png, a7.png, q8.png, r8.png)
INSERT INTO Cars
(Make, Model, Year, RegistrationNumber, VIN, Color, DailyRate, StatusId, CurrentMileage,
 FuelType, TransmissionType, Seats, Doors, LocationId, ImageFileName,
 RegistrationExpiryDate, InsuranceExpiryDate, TechnicalInspectionDate, IsActive, Notes)
VALUES
('Audi', 'A3', 2022, 'ZG-1234-AB', 'WAUZZZ8V0NA000001', 'Bijela', 70.00, 1, 25000,
 'Benzin', 'Automatik', 5, 5, 1, 'a3.png',
 '2025-09-15', '2025-09-15', '2025-09-01', 1, 'Kompaktni gradski auto, idealan za kraće najmove.'),

('Audi', 'A6', 2021, 'ZG-5678-CD', 'WAUZZZ4G0MN000002', 'Crna', 110.00, 1, 42000,
 'Dizel', 'Automatik', 5, 4, 1, 'a6.png',
 '2025-05-20', '2025-05-20', '2025-05-05', 1, 'Business klasa, često korišten za transfer menadžera.'),

('Audi', 'A7', 2023, 'ST-1111-EF', 'WAUZZZ4G0PN000003', 'Siva', 140.00, 1, 15000,
 'Benzin', 'Automatik', 5, 5, 2, 'a7.png',
 '2026-02-10', '2026-02-10', '2026-01-25', 1, 'Luksuzni coupe, atraktivan klijentima iz inozemstva.'),

('Audi', 'Q8', 2022, 'RI-2222-GH', 'WAUZZZ4M0NN000004', 'Tamno plava', 180.00, 1, 30000,
 'Dizel', 'Automatik', 5, 5, 3, 'q8.png',
 '2025-12-01', '2025-12-01', '2025-11-15', 1, 'Veliki SUV, idealan za obiteljska putovanja.'),

('Audi', 'R8', 2020, 'ZG-3333-IJ', 'WAUZZZ42ZLN000005', 'Crvena', 350.00, 1, 18000,
 'Benzin', 'Automatik', 2, 2, 1, 'r8.png',
 '2025-07-30', '2025-07-30', '2025-07-15', 1, 'Sportski model – najam uz posebne uvjete i depozit.');

-- Check lista stavki
INSERT INTO CheckItems (Name, Description, IsActive) VALUES
('Vanjska karoserija',   'Oštećenja, ogrebotine, udubljenja.', 1),
('Unutrašnjost vozila',  'Čistoća, tapecirung, oštećenja.',    1),
('Gume',                 'Profil, tlak, oštećenja.',           1),
('Svjetla i signalizacija','Kratka/dobra/žmigavci/kočiona.',   1),
('Tekućine',             'Ulje, kočiona, tekućina za stakla.', 1),
('Dokumentacija',        'Prometna, osiguranje, ključ.',       1);

-- Primjeri rezervacija (pazi da se datumi prilagode po potrebi)
INSERT INTO Bookings
(CarId, CustomerId, PickUpLocationId, DropOffLocationId, BookingStatusId,
 DriverUserId, CreatedByUserId, StartDate, EndDate, PlannedReturnDate,
 ActualReturnDate, DailyRate, TotalPrice, DiscountPercent, Notes, CreatedAt, CancelReason)
VALUES
-- Rezervacija u tijeku za Audi A3
(1, 1, 1, 1, 2,
 4, 2, '2025-04-01 09:00:00', '2025-04-05 09:00:00', '2025-04-05 09:00:00',
 NULL, 70.00, 70.00 * 4, 0, 'Službeni put, bez dodatnih usluga.', '2025-03-20 10:00:00', NULL),

-- Završena rezervacija za Audi A6
(2, 3, 1, 1, 3,
 5, 2, '2025-03-01 08:00:00', '2025-03-03 20:00:00', '2025-03-03 20:00:00',
 '2025-03-03 19:45:00', 110.00, 110.00 * 2, 10, 'Ugovoreni popust za firmu.', '2025-02-20 09:30:00', NULL),

-- Rezervirano za Audi Q8
(4, 2, 2, 2, 1,
 5, 3, '2025-06-10 10:00:00', '2025-06-15 10:00:00', '2025-06-15 10:00:00',
 NULL, 180.00, 180.00 * 5, 0, 'Obiteljski godišnji, dječja sjedalica.', '2025-05-15 14:00:00', NULL),

-- Otkazana rezervacija za Audi R8
(5, 1, 1, 1, 4,
 NULL, 2, '2025-05-01 09:00:00', '2025-05-03 09:00:00', '2025-05-03 09:00:00',
 NULL, 350.00, 350.00 * 2, 0, 'Klijent otkazao zbog promjene plana.', '2025-04-10 11:00:00', 'Otkazano na zahtjev klijenta.');

-- Primjeri pregleda vozila (pretpostavljamo da je prva rezervacija u tijeku)
-- Pregled prije iznajmljivanja
INSERT INTO VehicleInspections
(CarId, BookingId, PerformedByUserId, InspectionType, InspectionDate, Odometer,
 FuelLevelPercent, IsCleanInside, IsCleanOutside, DamageNotes, IsApproved, PhotosPath)
VALUES
(1, 1, 4, 'PRE_RENT', '2025-04-01 08:30:00', 25010,
 90, 1, 1, 'Blaga ogrebotina na zadnjem braniku.', 1, 'photos/booking1/pre/'),

-- Pregled nakon povratka (za završenu rezervaciju br. 2)
(2, 2, 5, 'POST_RENT', '2025-03-03 19:30:00', 42150,
 60, 1, 1, 'Nema novih oštećenja.', 1, 'photos/booking2/post/');

-- Detalji check-liste za prvi pregled
INSERT INTO VehicleChecks (InspectionId, CheckItemId, IsOk, Notes) VALUES
(1, 1, 1, 'Postojeća ogrebotina evidentirana u ugovoru.'),
(1, 2, 1, ''),
(1, 3, 1, ''),
(1, 4, 1, ''),
(1, 5, 1, ''),
(1, 6, 1, '');

-- Detalji za drugi pregled
INSERT INTO VehicleChecks (InspectionId, CheckItemId, IsOk, Notes) VALUES
(2, 1, 1, 'Nema novih oštećenja.'),
(2, 2, 1, ''),
(2, 3, 1, ''),
(2, 4, 1, ''),
(2, 5, 1, ''),
(2, 6, 1, '');

-- Primjer notifikacija – registracija za A6 (Id=2) istječe za manje od 3 tjedna
INSERT INTO Notifications
(Title, Message, NotificationTypeId, RelatedCarId, RelatedBookingId, RelatedUserId, CreatedAt, CreatedByUserId)
VALUES
('Registracija vozila ZG-5678-CD istječe',
 'Registracija vozila Audi A6 (ZG-5678-CD) istječe 2025-05-20. Potrebno je pokrenuti postupak registracije.',
 1, 2, NULL, NULL, '2025-04-29 08:00:00', 1),

('Danas počinje najam - rezervacija #1',
 'Klijent Tomislav Perić danas preuzima vozilo Audi A3 (ZG-1234-AB).',
 3, 1, 1, NULL, '2025-04-01 07:30:00', 2),

('Danas završava najam - rezervacija #1',
 'Klijent treba vratiti vozilo Audi A3 (ZG-1234-AB) danas do 09:00.',
 4, 1, 1, NULL, '2025-04-05 07:30:00', 2);

-- Dodjeli notifikacija korisnicima (npr. superadmin, oba admina)
INSERT INTO UserNotifications (NotificationId, UserId, IsRead)
VALUES
(1, 1, 0),
(1, 2, 0),
(2, 2, 0),
(2, 3, 0),
(3, 2, 0),
(3, 3, 0);
