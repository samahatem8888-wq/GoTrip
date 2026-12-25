-- ---------------------------------------------------------------------------
-- GoTrip - database schema and sample data
-- CNC111 Network and Web Programming - Phase II
--
-- Import this file in phpMyAdmin (Import tab) after starting MySQL in XAMPP.
-- It creates the database 'gotrip', all tables, and the sample catalogue.
-- Every destination, hotel, flight and activity below is the same data that
-- was previously hard-coded in js/data.js.
-- ---------------------------------------------------------------------------

CREATE DATABASE IF NOT EXISTS gotrip CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE gotrip;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS trip_activities;
DROP TABLE IF EXISTS trips;
DROP TABLE IF EXISTS favorites;
DROP TABLE IF EXISTS contact_messages;
DROP TABLE IF EXISTS hotel_features;
DROP TABLE IF EXISTS hotels;
DROP TABLE IF EXISTS flights;
DROP TABLE IF EXISTS activities;
DROP TABLE IF EXISTS destination_highlights;
DROP TABLE IF EXISTS destinations;
DROP TABLE IF EXISTS users;

-- ---------------------------------------------------------------------------
-- users: one row per registered visitor. Passwords are stored as bcrypt hashes
-- produced by password_hash() in PHP, never as plain text.
-- ---------------------------------------------------------------------------
CREATE TABLE users (
  id            INT UNSIGNED NOT NULL AUTO_INCREMENT,
  full_name     VARCHAR(80)  NOT NULL,
  email         VARCHAR(120) NOT NULL,
  phone         VARCHAR(20)  NULL,
  password_hash VARCHAR(255) NOT NULL,
  created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY uq_users_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- destinations: the catalogue that used to be GoTripData.destinations
-- ---------------------------------------------------------------------------
CREATE TABLE destinations (
  id           VARCHAR(40)  NOT NULL,
  name         VARCHAR(80)  NOT NULL,
  country      VARCHAR(60)  NOT NULL,
  region       VARCHAR(60)  NOT NULL,
  travel_type  VARCHAR(30)  NOT NULL,
  budget       VARCHAR(20)  NOT NULL,
  daily_budget DECIMAL(8,2) NOT NULL,
  image        VARCHAR(255) NOT NULL,
  description  TEXT         NOT NULL,
  sort_order   SMALLINT UNSIGNED NOT NULL DEFAULT 0,
  PRIMARY KEY (id),
  KEY idx_destinations_type (travel_type),
  KEY idx_destinations_budget (budget),
  KEY idx_destinations_name (name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE destination_highlights (
  id             INT UNSIGNED NOT NULL AUTO_INCREMENT,
  destination_id VARCHAR(40) NOT NULL,
  position       TINYINT UNSIGNED NOT NULL DEFAULT 0,
  highlight      VARCHAR(120) NOT NULL,
  PRIMARY KEY (id),
  KEY idx_highlights_destination (destination_id),
  CONSTRAINT fk_highlights_destination FOREIGN KEY (destination_id)
    REFERENCES destinations (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- activities: things to do, each one belongs to exactly one destination
-- ---------------------------------------------------------------------------
CREATE TABLE activities (
  id             VARCHAR(60)  NOT NULL,
  destination_id VARCHAR(40)  NOT NULL,
  name           VARCHAR(120) NOT NULL,
  category       VARCHAR(40)  NOT NULL,
  duration       VARCHAR(40)  NOT NULL,
  price          DECIMAL(8,2) NOT NULL,
  description    TEXT         NOT NULL,
  image          VARCHAR(255) NOT NULL,
  PRIMARY KEY (id),
  KEY idx_activities_destination (destination_id),
  CONSTRAINT fk_activities_destination FOREIGN KEY (destination_id)
    REFERENCES destinations (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- flights: sample flight options, each one flies to one destination
-- ---------------------------------------------------------------------------
CREATE TABLE flights (
  id             VARCHAR(60)  NOT NULL,
  destination_id VARCHAR(40)  NOT NULL,
  airline        VARCHAR(80)  NOT NULL,
  code           VARCHAR(60)  NOT NULL,
  from_city      VARCHAR(80)  NOT NULL,
  to_city        VARCHAR(80)  NOT NULL,
  depart         CHAR(5)      NOT NULL,
  arrive         CHAR(5)      NOT NULL,
  duration       VARCHAR(20)  NOT NULL,
  stops          VARCHAR(40)  NOT NULL,
  price          DECIMAL(8,2) NOT NULL,
  image          VARCHAR(255) NOT NULL,
  PRIMARY KEY (id),
  KEY idx_flights_destination (destination_id),
  CONSTRAINT fk_flights_destination FOREIGN KEY (destination_id)
    REFERENCES destinations (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- hotels and their feature lists
-- ---------------------------------------------------------------------------
CREATE TABLE hotels (
  id             VARCHAR(60)  NOT NULL,
  destination_id VARCHAR(40)  NOT NULL,
  name           VARCHAR(120) NOT NULL,
  city           VARCHAR(80)  NOT NULL,
  stars          TINYINT UNSIGNED NOT NULL,
  price          DECIMAL(8,2) NOT NULL,
  rating         DECIMAL(2,1) NOT NULL,
  tag            VARCHAR(60)  NOT NULL,
  image          VARCHAR(255) NOT NULL,
  PRIMARY KEY (id),
  KEY idx_hotels_destination (destination_id),
  CONSTRAINT fk_hotels_destination FOREIGN KEY (destination_id)
    REFERENCES destinations (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE hotel_features (
  id       INT UNSIGNED NOT NULL AUTO_INCREMENT,
  hotel_id VARCHAR(60) NOT NULL,
  position TINYINT UNSIGNED NOT NULL DEFAULT 0,
  feature  VARCHAR(80) NOT NULL,
  PRIMARY KEY (id),
  KEY idx_features_hotel (hotel_id),
  CONSTRAINT fk_features_hotel FOREIGN KEY (hotel_id)
    REFERENCES hotels (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- favorites: which destinations a logged-in user saved
-- ---------------------------------------------------------------------------
CREATE TABLE favorites (
  user_id        INT UNSIGNED NOT NULL,
  destination_id VARCHAR(40)  NOT NULL,
  created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (user_id, destination_id),
  KEY idx_favorites_destination (destination_id),
  CONSTRAINT fk_favorites_user FOREIGN KEY (user_id)
    REFERENCES users (id) ON DELETE CASCADE,
  CONSTRAINT fk_favorites_destination FOREIGN KEY (destination_id)
    REFERENCES destinations (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- trips: one saved itinerary. The total is calculated on the server.
-- ---------------------------------------------------------------------------
CREATE TABLE trips (
  id             INT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id        INT UNSIGNED NOT NULL,
  destination_id VARCHAR(40)  NOT NULL,
  flight_id      VARCHAR(60)  NULL,
  hotel_id       VARCHAR(60)  NULL,
  trip_date      DATE         NOT NULL,
  days           TINYINT UNSIGNED NOT NULL,
  travelers      TINYINT UNSIGNED NOT NULL,
  total          DECIMAL(10,2) NOT NULL DEFAULT 0.00,
  created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_trips_user (user_id),
  KEY idx_trips_destination (destination_id),
  KEY idx_trips_flight (flight_id),
  KEY idx_trips_hotel (hotel_id),
  CONSTRAINT fk_trips_user FOREIGN KEY (user_id)
    REFERENCES users (id) ON DELETE CASCADE,
  CONSTRAINT fk_trips_destination FOREIGN KEY (destination_id)
    REFERENCES destinations (id) ON DELETE CASCADE,
  CONSTRAINT fk_trips_flight FOREIGN KEY (flight_id)
    REFERENCES flights (id) ON DELETE SET NULL,
  CONSTRAINT fk_trips_hotel FOREIGN KEY (hotel_id)
    REFERENCES hotels (id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- One row per activity chosen for one day of one trip.
CREATE TABLE trip_activities (
  id          INT UNSIGNED NOT NULL AUTO_INCREMENT,
  trip_id     INT UNSIGNED NOT NULL,
  day_number  TINYINT UNSIGNED NOT NULL,
  activity_id VARCHAR(60)  NOT NULL,
  position    TINYINT UNSIGNED NOT NULL DEFAULT 0,
  PRIMARY KEY (id),
  UNIQUE KEY uq_trip_activity (trip_id, activity_id),
  KEY idx_trip_activities_activity (activity_id),
  CONSTRAINT fk_trip_activities_trip FOREIGN KEY (trip_id)
    REFERENCES trips (id) ON DELETE CASCADE,
  CONSTRAINT fk_trip_activities_activity FOREIGN KEY (activity_id)
    REFERENCES activities (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- contact_messages: what the contact form sends to the server
-- ---------------------------------------------------------------------------
CREATE TABLE contact_messages (
  id         INT UNSIGNED NOT NULL AUTO_INCREMENT,
  full_name  VARCHAR(80)  NOT NULL,
  email      VARCHAR(120) NOT NULL,
  subject    VARCHAR(120) NOT NULL,
  message    TEXT         NOT NULL,
  ip_address VARCHAR(45)  NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_contact_created (created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET FOREIGN_KEY_CHECKS = 1;

-- ===========================================================================
-- Sample data
-- ===========================================================================

-- Demo account: demo@gotrip.test / Demo1234
INSERT INTO users (full_name, email, phone, password_hash) VALUES
('Demo Traveler', 'demo@gotrip.test', '+201000000000', '$2y$12$eynX9XlHv.ReMFxmG3tDFerttN4yz3RLDqgCnt8AUkWgaFCM9ytHu');

INSERT INTO destinations (id, name, country, region, travel_type, budget, daily_budget, image, description, sort_order) VALUES
('hurghada', 'Hurghada', 'Egypt', 'Africa', 'Beach', 'Mid-range', 75, 'wiki:Hurghada', 'Red Sea beaches, island trips and vibrant marina life.', 0),
('cairo', 'Cairo', 'Egypt', 'Africa', 'Culture', 'Budget', 55, 'wiki:Cairo', 'Ancient landmarks, museums, historic markets and Nile experiences.', 1),
('luxor', 'Luxor', 'Egypt', 'Africa', 'Culture', 'Mid-range', 65, 'wiki:Luxor', 'An open-air museum of temples, royal tombs and Nile scenery.', 2),
('sharm', 'Sharm El Sheikh', 'Egypt', 'Africa', 'Beach', 'Budget', 80, 'wiki:Sharm el-Sheikh', 'Red Sea coral reefs, resort beaches and Sinai desert adventures.', 3),
('alexandria', 'Alexandria', 'Egypt', 'Africa', 'City', 'Budget', 50, 'wiki:Alexandria', 'Mediterranean waterfront, Greco-Roman heritage and historic gardens.', 4),
('aswan', 'Aswan', 'Egypt', 'Africa', 'Culture', 'Mid-range', 60, 'wiki:Aswan', 'Nubian culture, island temples and peaceful Nile landscapes.', 5),
('dahab', 'Dahab', 'Egypt', 'Africa', 'Beach', 'Mid-range', 65, 'wiki:Dahab', 'A laid-back Red Sea town known for diving, lagoons and mountain scenery.', 6),
('paris', 'Paris', 'France', 'Europe', 'City', 'Premium', 180, 'wiki:Paris', 'Art, architecture, neighbourhood cafés and iconic river views.', 7),
('istanbul', 'Istanbul', 'Türkiye', 'Asia', 'Culture', 'Premium', 95, 'wiki:Istanbul', 'A meeting point of continents with imperial landmarks, bazaars and Bosphorus views.', 8),
('bali', 'Bali', 'Indonesia', 'Asia', 'Beach', 'Premium', 150, 'wiki:Bali', 'Tropical coastlines, Hindu temples, rice terraces and island culture.', 9),
('rome', 'Rome', 'Italy', 'Europe', 'City', 'Mid-range', 170, 'wiki:Rome', 'Ancient Roman sites, grand piazzas, art and Italian food.', 10),
('dubai', 'Dubai', 'United Arab Emirates', 'Asia', 'City', 'Premium', 190, 'wiki:Dubai', 'Modern architecture, desert experiences, beaches and waterfront districts.', 11),
('maldives', 'Maldives', 'Maldives', 'Asia', 'Beach', 'Premium', 220, 'commons:Aerial shot, Maldives.jpg', 'Coral atolls, turquoise lagoons and island resort experiences.', 12);

INSERT INTO destination_highlights (destination_id, position, highlight) VALUES
('hurghada', 0, 'Giftun Islands'),
('hurghada', 1, 'Hurghada Marina'),
('hurghada', 2, 'El Mina Mosque'),
('hurghada', 3, 'Desert Safari'),
('cairo', 0, 'Giza Pyramids'),
('cairo', 1, 'Egyptian Museum'),
('cairo', 2, 'Khan el-Khalili'),
('cairo', 3, 'Citadel of Saladin'),
('luxor', 0, 'Karnak Temple'),
('luxor', 1, 'Valley of the Kings'),
('luxor', 2, 'Luxor Temple'),
('luxor', 3, 'Hatshepsut Temple'),
('sharm', 0, 'Ras Mohammed'),
('sharm', 1, 'Naama Bay'),
('sharm', 2, 'SOHO Square'),
('sharm', 3, 'Tiran Island'),
('alexandria', 0, 'Bibliotheca Alexandrina'),
('alexandria', 1, 'Qaitbay Citadel'),
('alexandria', 2, 'Montaza Palace'),
('alexandria', 3, 'Roman Amphitheatre'),
('aswan', 0, 'Philae Temple'),
('aswan', 1, 'Nubian Village'),
('aswan', 2, 'Unfinished Obelisk'),
('aswan', 3, 'Abu Simbel'),
('dahab', 0, 'Blue Hole'),
('dahab', 1, 'Blue Lagoon'),
('dahab', 2, 'Lighthouse Reef'),
('dahab', 3, 'Mount Sinai'),
('paris', 0, 'Eiffel Tower'),
('paris', 1, 'Louvre Museum'),
('paris', 2, 'Notre-Dame'),
('paris', 3, 'Montmartre'),
('istanbul', 0, 'Hagia Sophia'),
('istanbul', 1, 'Blue Mosque'),
('istanbul', 2, 'Topkapi Palace'),
('istanbul', 3, 'Grand Bazaar'),
('bali', 0, 'Uluwatu Temple'),
('bali', 1, 'Ubud Rice Terraces'),
('bali', 2, 'Nusa Penida'),
('bali', 3, 'Seminyak Beach'),
('rome', 0, 'Colosseum'),
('rome', 1, 'Roman Forum'),
('rome', 2, 'Trevi Fountain'),
('rome', 3, 'Vatican Museums'),
('dubai', 0, 'Burj Khalifa'),
('dubai', 1, 'Dubai Mall'),
('dubai', 2, 'Dubai Marina'),
('dubai', 3, 'Old Dubai'),
('maldives', 0, 'Snorkelling reefs'),
('maldives', 1, 'Sandbank picnic'),
('maldives', 2, 'Island hopping'),
('maldives', 3, 'Sunset cruise');

INSERT INTO activities (id, destination_id, name, category, duration, price, description, image) VALUES
('hurghada-act-1', 'hurghada', 'Giftun Island National Park boat trip', 'Sea & Islands', '5–6 hours', 35, 'Boat excursion for swimming and snorkelling around the Giftun Islands.', 'wiki:Giftun Island'),
('hurghada-act-2', 'hurghada', 'Orange Bay', 'Beach', 'Full day', 45, 'Spend time at the well-known beach club on Giftun Island.', 'wiki:Orange Bay (Egypt)'),
('hurghada-act-3', 'hurghada', 'Hurghada Marina promenade', 'Explore', '2 hours', 0, 'Walk beside yachts, cafés and waterfront restaurants.', 'wiki:Hurghada Marina'),
('hurghada-act-4', 'hurghada', 'El Mina Mosque', 'Culture', '1 hour', 0, 'Visit the prominent mosque near the marina.', 'wiki:El Mina Mosque'),
('hurghada-act-5', 'hurghada', 'Hurghada Grand Aquarium', 'Family', '2 hours', 18, 'Explore marine exhibits and the underwater tunnel.', 'wiki:Hurghada Grand Aquarium'),
('hurghada-act-6', 'hurghada', 'Desert quad biking safari', 'Adventure', '3–4 hours', 28, 'Join a guided quad-bike trip into the Eastern Desert.', 'commons:Dahab - Egypte 07-2012 (7609939934).jpg'),
('hurghada-act-7', 'hurghada', 'Mahmya Island beach day', 'Beach', 'Full day', 48, 'Relax on the beach and enjoy Red Sea views.', 'wiki:Mahmya Island'),
('hurghada-act-8', 'hurghada', 'Dolphin House (Sha''ab Samadai) excursion', 'Sea & Islands', 'Full day', 55, 'A boat trip to a reef area known for dolphin encounters.', 'photo:https://dive-marsaalam.com/images/sites/shaab-samadai.webp'),
('cairo-act-1', 'cairo', 'Giza Pyramids and Great Sphinx', 'History', '4 hours', 20, 'Explore the Giza Plateau and the Great Sphinx.', 'wiki:Great Sphinx of Giza'),
('cairo-act-2', 'cairo', 'Grand Egyptian Museum', 'Culture', '3–4 hours', 25, 'Discover the collections and galleries at the Grand Egyptian Museum.', 'commons:The Grand Egyptian Museum.jpg'),
('cairo-act-3', 'cairo', 'Egyptian Museum in Tahrir', 'Culture', '2 hours', 12, 'Visit the historic museum in Tahrir Square.', 'commons:Egyptian museum at Tahrir Square, Cairo..jpg'),
('cairo-act-4', 'cairo', 'Khan el-Khalili Bazaar', 'Shopping', '2 hours', 0, 'Browse traditional shops and cafés in the historic bazaar.', 'wiki:Khan el-Khalili'),
('cairo-act-5', 'cairo', 'Saladin Citadel and Mosque of Muhammad Ali', 'History', '2–3 hours', 10, 'Explore the citadel and its landmark mosque.', 'wiki:Cairo Citadel'),
('cairo-act-6', 'cairo', 'Coptic Cairo walking tour', 'Culture', '2 hours', 8, 'Visit historic churches and landmarks in Old Cairo.', 'wiki:Coptic Cairo'),
('cairo-act-7', 'cairo', 'Al-Azhar Park', 'Nature', '2 hours', 5, 'Enjoy landscaped gardens and views over historic Cairo.', 'wiki:Al-Azhar Park'),
('cairo-act-8', 'cairo', 'Nile dinner cruise', 'Food & Views', '3 hours', 32, 'See the city from the Nile during an evening cruise.', 'wiki:Nile'),
('luxor-act-1', 'luxor', 'Karnak Temple Complex', 'History', '3 hours', 15, 'Walk through the vast temple complex and its Great Hypostyle Hall.', 'wiki:Precinct of Amun-Re'),
('luxor-act-2', 'luxor', 'Valley of the Kings', 'History', '3 hours', 22, 'Visit the royal burial ground on Luxor''s West Bank.', 'wiki:Valley of the Kings'),
('luxor-act-3', 'luxor', 'Luxor Temple', 'History', '2 hours', 12, 'Explore the temple in the heart of modern Luxor.', 'wiki:Luxor Temple'),
('luxor-act-4', 'luxor', 'Temple of Hatshepsut at Deir el-Bahari', 'History', '2 hours', 12, 'See the terraced mortuary temple beneath the cliffs.', 'wiki:Mortuary Temple of Hatshepsut'),
('luxor-act-5', 'luxor', 'Colossi of Memnon', 'History', '45 minutes', 0, 'Stop at the monumental statues on the West Bank.', 'wiki:Colossi of Memnon'),
('luxor-act-6', 'luxor', 'Medinet Habu Temple', 'History', '2 hours', 10, 'Discover the richly decorated mortuary temple of Ramesses III.', 'wiki:Medinet Habu'),
('luxor-act-7', 'luxor', 'Nile felucca sunset sail', 'Relax', '1 hour', 12, 'Sail on the Nile and enjoy the sunset.', 'wiki:Felucca'),
('luxor-act-8', 'luxor', 'Hot-air balloon flight over Luxor', 'Adventure', '3 hours', 75, 'See the West Bank landscape from above at sunrise.', 'wiki:Hot air ballooning'),
('sharm-act-1', 'sharm', 'Ras Mohammed National Park', 'Nature', 'Half day', 30, 'Explore protected coastlines and famous snorkelling reefs.', 'wiki:Ras Muhammad National Park'),
('sharm-act-2', 'sharm', 'Tiran Island boat trip', 'Sea & Islands', 'Full day', 45, 'Take a boat excursion to reefs around Tiran Island.', 'wiki:Tiran Island'),
('sharm-act-3', 'sharm', 'Naama Bay promenade', 'Explore', '2 hours', 0, 'Enjoy the waterfront shops, cafés and restaurants.', 'wiki:Naama Bay'),
('sharm-act-4', 'sharm', 'SOHO Square', 'Entertainment', '2 hours', 0, 'Explore the dining and entertainment complex.', 'wiki:SOHO Square Sharm El Sheikh'),
('sharm-act-5', 'sharm', 'Sharm El Sheikh Old Market', 'Shopping', '2 hours', 0, 'Browse local shops and traditional market streets.', 'wiki:Old Market, Sharm El Sheikh'),
('sharm-act-6', 'sharm', 'Saint Catherine''s Monastery day trip', 'Culture', 'Full day', 55, 'Visit the historic monastery in the Sinai mountains.', 'commons:Saint Catherine''s Monastery, Sinai, Egypt.jpg'),
('sharm-act-7', 'sharm', 'Sinai desert quad safari', 'Adventure', '3 hours', 25, 'Join a guided desert ride outside the resort area.', 'wiki:Sinai Peninsula'),
('sharm-act-8', 'sharm', 'Snorkelling at Shark''s Bay', 'Sea & Islands', '3 hours', 18, 'Explore accessible Red Sea coral reefs.', 'wiki:Snorkelling at Shark''s Bay'),
('alexandria-act-1', 'alexandria', 'Bibliotheca Alexandrina', 'Culture', '2 hours', 5, 'Visit the modern library and its cultural exhibitions.', 'commons:Bibliotheca Alexandrina GLAM EGY 05.jpg'),
('alexandria-act-2', 'alexandria', 'Citadel of Qaitbay', 'History', '1–2 hours', 5, 'Explore the seaside fortress on the site of the ancient Lighthouse.', 'wiki:Citadel of Qaitbay'),
('alexandria-act-3', 'alexandria', 'Catacombs of Kom el Shoqafa', 'History', '1 hour', 8, 'Discover the underground Roman-era tomb complex.', 'wiki:Catacombs of Kom el Shoqafa'),
('alexandria-act-4', 'alexandria', 'Roman Amphitheatre at Kom el-Dikka', 'History', '1 hour', 5, 'See the archaeological remains in central Alexandria.', 'wiki:Roman Theatre, Alexandria'),
('alexandria-act-5', 'alexandria', 'Montaza Palace Gardens', 'Nature', '2 hours', 5, 'Walk through the gardens beside the Mediterranean.', 'wiki:Montaza Palace'),
('alexandria-act-6', 'alexandria', 'Alexandria National Museum', 'Culture', '1–2 hours', 5, 'Learn about the city''s layered history.', 'wiki:Alexandria National Museum'),
('alexandria-act-7', 'alexandria', 'Stanley Bridge and Corniche walk', 'Explore', '1 hour', 0, 'Enjoy the waterfront promenade and sea views.', 'wiki:Stanley Bridge'),
('alexandria-act-8', 'alexandria', 'Anfushi and Fish Market area', 'Food', '2 hours', 18, 'Explore the historic harbour area and local seafood restaurants.', 'wiki:Anfushi'),
('aswan-act-1', 'aswan', 'Philae Temple', 'History', '2–3 hours', 15, 'Reach the island temple by motorboat and explore its monuments.', 'wiki:Temple of Isis (Philae)'),
('aswan-act-2', 'aswan', 'Nubian Village visit', 'Culture', '2 hours', 15, 'Visit a Nubian village and learn about local traditions.', 'wiki:Nubian people'),
('aswan-act-3', 'aswan', 'Unfinished Obelisk', 'History', '1 hour', 8, 'See the ancient granite quarry and unfinished obelisk.', 'wiki:Unfinished obelisk'),
('aswan-act-4', 'aswan', 'Aswan High Dam', 'Engineering', '1 hour', 5, 'Learn about the dam and its role in the Nile.', 'wiki:Aswan Dam'),
('aswan-act-5', 'aswan', 'Nile felucca around Elephantine Island', 'Relax', '1 hour', 12, 'Sail around the islands and riverbanks.', 'wiki:Elephantine'),
('aswan-act-6', 'aswan', 'Nubian Museum', 'Culture', '2 hours', 8, 'Explore Nubian history and heritage.', 'wiki:Nubian Museum'),
('aswan-act-7', 'aswan', 'Abu Simbel Temples day trip', 'History', 'Full day', 45, 'Visit the monumental temples of Ramesses II.', 'wiki:Abu Simbel temples'),
('aswan-act-8', 'aswan', 'Kitchener''s Island Botanical Garden', 'Nature', '1–2 hours', 5, 'Walk among plants and shaded paths on the island.', 'wiki:Kitchener''s Island Botanical Garden'),
('dahab-act-1', 'dahab', 'Blue Hole', 'Sea & Islands', '3 hours', 10, 'Visit the famous shore-access dive and snorkelling site.', 'wiki:Blue Hole (Dahab)'),
('dahab-act-2', 'dahab', 'Blue Lagoon', 'Beach', 'Half day', 20, 'Spend time at the remote lagoon north of Dahab.', 'wiki:Blue Lagoon (Dahab)'),
('dahab-act-3', 'dahab', 'Lighthouse Reef', 'Sea & Islands', '2 hours', 8, 'Explore one of Dahab''s popular shore-diving areas.', 'wiki:Lighthouse Reef (Dahab)'),
('dahab-act-4', 'dahab', 'Three Pools', 'Sea & Islands', '3 hours', 12, 'Snorkel across a series of reef pools.', 'wiki:Three Pools (Dahab)'),
('dahab-act-5', 'dahab', 'Dahab promenade and Assalah', 'Explore', '2 hours', 0, 'Walk through the town''s waterfront and café areas.', 'wiki:Assalah, Dahab'),
('dahab-act-6', 'dahab', 'Colored Canyon excursion', 'Adventure', 'Half day', 35, 'Explore the rock formations on a guided desert trip.', 'wiki:Colored Canyon, Egypt'),
('dahab-act-7', 'dahab', 'Mount Sinai sunrise hike', 'Adventure', 'Full night', 45, 'Join a guided night hike to the summit.', 'wiki:Mount Sinai'),
('dahab-act-8', 'dahab', 'Dahab Bedouin dinner', 'Food & Culture', '3 hours', 22, 'Enjoy a traditional-style dinner in a desert setting.', 'wiki:Bedouin'),
('paris-act-1', 'paris', 'Eiffel Tower', 'Landmark', '2 hours', 32, 'Visit the landmark and its observation levels.', 'commons:Eiffel tower at Paris.jpg'),
('paris-act-2', 'paris', 'Louvre Museum', 'Art & Culture', '3 hours', 25, 'Explore one of the world''s major art museums.', 'wiki:Louvre'),
('paris-act-3', 'paris', 'Musée d''Orsay', 'Art & Culture', '2–3 hours', 18, 'Discover Impressionist and Post-Impressionist collections.', 'wiki:Musée d''Orsay'),
('paris-act-4', 'paris', 'Seine river cruise', 'Relax', '1 hour', 18, 'See central Paris landmarks from the river.', 'wiki:Seine'),
('paris-act-5', 'paris', 'Montmartre and Sacré-Cœur', 'Explore', '2 hours', 0, 'Walk the hilltop neighbourhood and visit the basilica.', 'wiki:Montmartre'),
('paris-act-6', 'paris', 'Notre-Dame Cathedral area', 'History', '1 hour', 0, 'Explore Île de la Cité and the cathedral surroundings.', 'wiki:Notre-Dame de Paris'),
('paris-act-7', 'paris', 'Arc de Triomphe and Champs-Élysées', 'Landmark', '2 hours', 16, 'Visit the monument and walk along the avenue.', 'wiki:Arc de Triomphe'),
('paris-act-8', 'paris', 'Palace of Versailles day trip', 'Culture', 'Full day', 25, 'Explore the palace and its gardens outside central Paris.', 'wiki:Palace of Versailles'),
('istanbul-act-1', 'istanbul', 'Hagia Sophia', 'History', '1–2 hours', 20, 'Visit the landmark in the historic Sultanahmet district.', 'wiki:Hagia Sophia'),
('istanbul-act-2', 'istanbul', 'Blue Mosque (Sultan Ahmed Mosque)', 'Culture', '1 hour', 0, 'Explore the famous imperial mosque; visitor access follows prayer times.', 'wiki:Sultan Ahmed Mosque'),
('istanbul-act-3', 'istanbul', 'Topkapı Palace', 'History', '3 hours', 25, 'Discover the former Ottoman imperial palace.', 'wiki:Topkapı Palace'),
('istanbul-act-4', 'istanbul', 'Basilica Cistern', 'History', '1 hour', 15, 'Walk through the atmospheric underground water cistern.', 'wiki:Basilica Cistern'),
('istanbul-act-5', 'istanbul', 'Grand Bazaar', 'Shopping', '2 hours', 0, 'Browse the historic covered market.', 'wiki:Grand Bazaar, Istanbul'),
('istanbul-act-6', 'istanbul', 'Spice Bazaar', 'Shopping', '1 hour', 0, 'Explore the market''s spice and food stalls.', 'wiki:Spice Bazaar, Istanbul'),
('istanbul-act-7', 'istanbul', 'Bosphorus sightseeing cruise', 'Views', '2 hours', 20, 'See waterfront palaces and bridges from the water.', 'commons:Bosphorus cruise ship Istanbul.jpg'),
('istanbul-act-8', 'istanbul', 'Galata Tower and Karaköy', 'Explore', '2 hours', 18, 'Visit the tower area and explore nearby streets.', 'commons:Golden Horn - Galata Tower and the Karaköy shore.jpg'),
('bali-act-1', 'bali', 'Uluwatu Temple', 'Culture', '2 hours', 5, 'Visit the clifftop temple overlooking the Indian Ocean.', 'wiki:Uluwatu Temple'),
('bali-act-2', 'bali', 'Tegallalang Rice Terraces', 'Nature', '2 hours', 5, 'Walk through Bali''s famous terraced rice landscape.', 'commons:Tegallalang Rice Terraces Bali.jpg'),
('bali-act-3', 'bali', 'Sacred Monkey Forest Sanctuary', 'Nature', '2 hours', 8, 'Explore the forest sanctuary in Ubud.', 'wiki:Sacred Monkey Forest Sanctuary'),
('bali-act-4', 'bali', 'Tirta Empul Temple', 'Culture', '2 hours', 5, 'Visit the water temple known for its purification pools.', 'wiki:Tirta Empul'),
('bali-act-5', 'bali', 'Nusa Penida island day trip', 'Sea & Islands', 'Full day', 45, 'Take a boat trip to the island''s coastal viewpoints.', 'wiki:Nusa Penida'),
('bali-act-6', 'bali', 'Seminyak Beach', 'Beach', '2 hours', 0, 'Enjoy the beach and nearby cafés.', 'wiki:Seminyak'),
('bali-act-7', 'bali', 'Tanah Lot Temple', 'Culture', '2 hours', 5, 'Visit the sea temple, especially around sunset.', 'wiki:Tanah Lot'),
('bali-act-8', 'bali', 'Mount Batur sunrise trek', 'Adventure', 'Full night', 35, 'Join a guided sunrise hike on the volcano.', 'wiki:Mount Batur'),
('rome-act-1', 'rome', 'Colosseum', 'History', '2–3 hours', 20, 'Explore the ancient amphitheatre with a timed entry.', 'wiki:Colosseum'),
('rome-act-2', 'rome', 'Roman Forum and Palatine Hill', 'History', '2 hours', 20, 'Walk through the centre of ancient Roman public life.', 'wiki:Roman Forum'),
('rome-act-3', 'rome', 'Vatican Museums and Sistine Chapel', 'Art & Culture', '3 hours', 30, 'Discover the Vatican collections and Sistine Chapel.', 'commons:Vatican Sistine Chapel 2020 ceiling.jpg'),
('rome-act-4', 'rome', 'St Peter''s Basilica', 'Culture', '1–2 hours', 0, 'Visit the major basilica in Vatican City.', 'wiki:St Peter''s Basilica'),
('rome-act-5', 'rome', 'Pantheon', 'History', '1 hour', 5, 'See the remarkably preserved ancient Roman temple.', 'wiki:Pantheon, Rome'),
('rome-act-6', 'rome', 'Trevi Fountain', 'Landmark', '30 minutes', 0, 'Visit the famous Baroque fountain.', 'wiki:Trevi Fountain'),
('rome-act-7', 'rome', 'Borghese Gallery and Gardens', 'Art & Nature', '2–3 hours', 15, 'Explore the art collection and surrounding gardens.', 'wiki:Galleria Borghese'),
('rome-act-8', 'rome', 'Trastevere neighbourhood walk', 'Food & Explore', '2 hours', 15, 'Discover narrow lanes, restaurants and local atmosphere.', 'wiki:Trastevere'),
('dubai-act-1', 'dubai', 'Burj Khalifa At The Top', 'Landmark', '2 hours', 45, 'Visit the observation decks in the world''s tallest building.', 'wiki:Burj Khalifa'),
('dubai-act-2', 'dubai', 'Dubai Mall and Dubai Fountain', 'Explore', '3 hours', 0, 'Explore the mall and watch the fountain show.', 'wiki:The Dubai Mall'),
('dubai-act-3', 'dubai', 'Museum of the Future', 'Culture', '2 hours', 40, 'Visit the immersive future-focused museum.', 'wiki:Museum of the Future'),
('dubai-act-4', 'dubai', 'Al Fahidi Historical Neighbourhood', 'Culture', '2 hours', 0, 'Walk through restored lanes and heritage buildings.', 'wiki:Al Fahidi'),
('dubai-act-5', 'dubai', 'Dubai Creek abra ride and souks', 'Explore', '1 hour', 2, 'Cross the creek by traditional abra and visit the souks.', 'wiki:Dubai Creek'),
('dubai-act-6', 'dubai', 'Dubai Marina and JBR Walk', 'Explore', '2 hours', 0, 'Enjoy the waterfront promenade and beach district.', 'wiki:Dubai Marina'),
('dubai-act-7', 'dubai', 'Desert safari with dinner', 'Adventure', '6 hours', 55, 'Join a guided desert excursion with evening camp activities.', 'wiki:Arabian Desert'),
('dubai-act-8', 'dubai', 'Palm Jumeirah viewpoint', 'Views', '1 hour', 25, 'Enjoy views over the Palm and coastline.', 'wiki:Palm Jumeirah'),
('maldives-act-1', 'maldives', 'House reef snorkelling', 'Sea & Islands', '2 hours', 35, 'Explore coral and marine life around the resort island.', 'wiki:House reef'),
('maldives-act-2', 'maldives', 'Sandbank picnic', 'Beach', 'Half day', 65, 'Take a boat to a small sandbank for a beach picnic.', 'wiki:Sandbank'),
('maldives-act-3', 'maldives', 'Local island visit', 'Culture', 'Half day', 45, 'Visit an inhabited island and learn about local life.', 'wiki:Maafushi'),
('maldives-act-4', 'maldives', 'Dolphin sunset cruise', 'Sea & Islands', '2 hours', 55, 'Join an evening boat trip to look for dolphins.', 'wiki:Spinner dolphin'),
('maldives-act-5', 'maldives', 'Guided scuba diving', 'Adventure', 'Half day', 85, 'Explore an atoll dive site with a certified dive centre.', 'wiki:Scuba diving'),
('maldives-act-6', 'maldives', 'Traditional fishing trip', 'Sea & Islands', '2 hours', 45, 'Experience a local fishing excursion.', 'wiki:Fishing in the Maldives'),
('maldives-act-7', 'maldives', 'Paddleboarding in the lagoon', 'Adventure', '1 hour', 25, 'Explore the calm lagoon by paddleboard.', 'wiki:Standup paddleboarding'),
('maldives-act-8', 'maldives', 'Resort spa treatment', 'Relax', '1 hour', 75, 'Enjoy a spa session at the island resort.', 'wiki:Spa');

INSERT INTO flights (id, destination_id, airline, code, from_city, to_city, depart, arrive, duration, stops, price, image) VALUES
('hurghada-flight-1', 'hurghada', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Hurghada', '07:30', '09:00', '1h 30m', 'Non-stop option', 90, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('hurghada-flight-2', 'hurghada', 'Air Cairo', 'Sample itinerary', 'Cairo', 'Hurghada', '12:15', '13:45', '1h 30m', 'Connecting option', 115, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('hurghada-flight-3', 'hurghada', 'Nile Air', 'Sample itinerary', 'Cairo', 'Hurghada', '18:20', '19:50', '1h 30m', 'Connecting option', 145, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('cairo-flight-1', 'cairo', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Cairo', '07:30', '09:00', '1h 30m', 'Non-stop option', 102, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('cairo-flight-2', 'cairo', 'Air Cairo', 'Sample itinerary', 'Cairo', 'Cairo', '12:15', '13:45', '1h 30m', 'Connecting option', 129, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('cairo-flight-3', 'cairo', 'Nile Air', 'Sample itinerary', 'Cairo', 'Cairo', '18:20', '19:50', '1h 30m', 'Connecting option', 161, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('luxor-flight-1', 'luxor', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Luxor', '07:30', '09:00', '1h 30m', 'Non-stop option', 114, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('luxor-flight-2', 'luxor', 'Air Cairo', 'Sample itinerary', 'Cairo', 'Luxor', '12:15', '13:45', '1h 30m', 'Connecting option', 143, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('luxor-flight-3', 'luxor', 'Nile Air', 'Sample itinerary', 'Cairo', 'Luxor', '18:20', '19:50', '1h 30m', 'Connecting option', 177, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('sharm-flight-1', 'sharm', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Sharm El Sheikh', '07:30', '09:00', '1h 30m', 'Non-stop option', 126, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('sharm-flight-2', 'sharm', 'Air Cairo', 'Sample itinerary', 'Cairo', 'Sharm El Sheikh', '12:15', '13:45', '1h 30m', 'Connecting option', 157, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('sharm-flight-3', 'sharm', 'Nile Air', 'Sample itinerary', 'Cairo', 'Sharm El Sheikh', '18:20', '19:50', '1h 30m', 'Connecting option', 193, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('alexandria-flight-1', 'alexandria', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Alexandria', '07:30', '09:00', '1h 30m', 'Non-stop option', 138, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('alexandria-flight-2', 'alexandria', 'Air Cairo', 'Sample itinerary', 'Cairo', 'Alexandria', '12:15', '13:45', '1h 30m', 'Connecting option', 171, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('alexandria-flight-3', 'alexandria', 'Nile Air', 'Sample itinerary', 'Cairo', 'Alexandria', '18:20', '19:50', '1h 30m', 'Connecting option', 209, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('aswan-flight-1', 'aswan', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Aswan', '07:30', '09:00', '1h 30m', 'Non-stop option', 150, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('aswan-flight-2', 'aswan', 'Air Cairo', 'Sample itinerary', 'Cairo', 'Aswan', '12:15', '13:45', '1h 30m', 'Connecting option', 185, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('aswan-flight-3', 'aswan', 'Nile Air', 'Sample itinerary', 'Cairo', 'Aswan', '18:20', '19:50', '1h 30m', 'Connecting option', 225, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('dahab-flight-1', 'dahab', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Dahab', '07:30', '09:00', '1h 30m', 'Non-stop option', 162, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('dahab-flight-2', 'dahab', 'Air Cairo', 'Sample itinerary', 'Cairo', 'Dahab', '12:15', '13:45', '1h 30m', 'Connecting option', 199, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('dahab-flight-3', 'dahab', 'Nile Air', 'Sample itinerary', 'Cairo', 'Dahab', '18:20', '19:50', '1h 30m', 'Connecting option', 241, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('paris-flight-1', 'paris', 'Air France', 'Sample itinerary', 'Cairo', 'Paris', '07:30', '09:00', '1h 30m', 'Non-stop option', 174, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('paris-flight-2', 'paris', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Paris', '12:15', '13:45', '1h 30m', 'Connecting option', 213, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('paris-flight-3', 'paris', 'Turkish Airlines', 'Sample itinerary', 'Cairo', 'Paris', '18:20', '19:50', '1h 30m', 'Connecting option', 257, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('istanbul-flight-1', 'istanbul', 'Turkish Airlines', 'Sample itinerary', 'Cairo', 'Istanbul', '07:30', '09:00', '1h 30m', 'Non-stop option', 186, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('istanbul-flight-2', 'istanbul', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Istanbul', '12:15', '13:45', '1h 30m', 'Connecting option', 227, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('istanbul-flight-3', 'istanbul', 'Pegasus Airlines', 'Sample itinerary', 'Cairo', 'Istanbul', '18:20', '19:50', '1h 30m', 'Connecting option', 273, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('bali-flight-1', 'bali', 'Garuda Indonesia', 'Sample itinerary', 'Cairo', 'Bali', '07:30', '09:00', '1h 30m', 'Non-stop option', 198, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('bali-flight-2', 'bali', 'Singapore Airlines', 'Sample itinerary', 'Cairo', 'Bali', '12:15', '13:45', '1h 30m', 'Connecting option', 241, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('bali-flight-3', 'bali', 'Qatar Airways', 'Sample itinerary', 'Cairo', 'Bali', '18:20', '19:50', '1h 30m', 'Connecting option', 289, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('rome-flight-1', 'rome', 'ITA Airways', 'Sample itinerary', 'Cairo', 'Rome', '07:30', '09:00', '1h 30m', 'Non-stop option', 210, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('rome-flight-2', 'rome', 'EgyptAir', 'Sample itinerary', 'Cairo', 'Rome', '12:15', '13:45', '1h 30m', 'Connecting option', 255, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('rome-flight-3', 'rome', 'Turkish Airlines', 'Sample itinerary', 'Cairo', 'Rome', '18:20', '19:50', '1h 30m', 'Connecting option', 305, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('dubai-flight-1', 'dubai', 'Emirates', 'Sample itinerary', 'Cairo', 'Dubai', '07:30', '09:00', '1h 30m', 'Non-stop option', 222, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('dubai-flight-2', 'dubai', 'flydubai', 'Sample itinerary', 'Cairo', 'Dubai', '12:15', '13:45', '1h 30m', 'Connecting option', 269, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('dubai-flight-3', 'dubai', 'Etihad Airways', 'Sample itinerary', 'Cairo', 'Dubai', '18:20', '19:50', '1h 30m', 'Connecting option', 321, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80'),
('maldives-flight-1', 'maldives', 'Emirates', 'Sample itinerary', 'Cairo', 'Maldives', '07:30', '09:00', '1h 30m', 'Non-stop option', 234, 'https://images.unsplash.com/photo-1436491865332-7a61a109cc05?auto=format&fit=crop&w=700&q=80'),
('maldives-flight-2', 'maldives', 'Qatar Airways', 'Sample itinerary', 'Cairo', 'Maldives', '12:15', '13:45', '1h 30m', 'Connecting option', 283, 'https://images.unsplash.com/photo-1542296332-2e4473faf563?auto=format&fit=crop&w=700&q=80'),
('maldives-flight-3', 'maldives', 'Etihad Airways', 'Sample itinerary', 'Cairo', 'Maldives', '18:20', '19:50', '1h 30m', 'Connecting option', 337, 'https://images.unsplash.com/photo-1506015391300-4802dc74de2e?auto=format&fit=crop&w=700&q=80');

INSERT INTO hotels (id, destination_id, name, city, stars, price, rating, tag, image) VALUES
('hurghada-hotel-1', 'hurghada', 'Steigenberger ALDAU Beach Hotel', 'Hurghada', 3, 65, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('hurghada-hotel-2', 'hurghada', 'Hilton Hurghada Plaza', 'Hurghada', 4, 95, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('hurghada-hotel-3', 'hurghada', 'Jaz Aquamarine Resort', 'Hurghada', 5, 145, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('cairo-hotel-1', 'cairo', 'Cairo Marriott Hotel & Omar Khayyam Casino', 'Cairo', 3, 70, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('cairo-hotel-2', 'cairo', 'Kempinski Nile Hotel Garden City Cairo', 'Cairo', 4, 102, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('cairo-hotel-3', 'cairo', 'Steigenberger Hotel El Tahrir', 'Cairo', 5, 154, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('luxor-hotel-1', 'luxor', 'Sofitel Winter Palace Luxor', 'Luxor', 3, 75, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('luxor-hotel-2', 'luxor', 'Steigenberger Nile Palace Luxor', 'Luxor', 4, 109, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('luxor-hotel-3', 'luxor', 'Hilton Luxor Resort & Spa', 'Luxor', 5, 163, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('sharm-hotel-1', 'sharm', 'Rixos Premium Seagate', 'Sharm El Sheikh', 3, 80, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('sharm-hotel-2', 'sharm', 'Four Seasons Resort Sharm El Sheikh', 'Sharm El Sheikh', 4, 116, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('sharm-hotel-3', 'sharm', 'SUNRISE Arabian Beach Resort', 'Sharm El Sheikh', 5, 172, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('alexandria-hotel-1', 'alexandria', 'Four Seasons Hotel Alexandria at San Stefano', 'Alexandria', 3, 85, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('alexandria-hotel-2', 'alexandria', 'Steigenberger Cecil Hotel', 'Alexandria', 4, 123, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('alexandria-hotel-3', 'alexandria', 'Hilton Alexandria Corniche', 'Alexandria', 5, 181, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('aswan-hotel-1', 'aswan', 'Sofitel Legend Old Cataract Aswan', 'Aswan', 3, 90, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('aswan-hotel-2', 'aswan', 'Mövenpick Resort Aswan', 'Aswan', 4, 130, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('aswan-hotel-3', 'aswan', 'Tolip Aswan Hotel', 'Aswan', 5, 190, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('dahab-hotel-1', 'dahab', 'JAZ Dahabeya', 'Dahab', 3, 95, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('dahab-hotel-2', 'dahab', 'Safir Dahab Resort', 'Dahab', 4, 137, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('dahab-hotel-3', 'dahab', 'Tropitel Dahab Oasis', 'Dahab', 5, 199, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('paris-hotel-1', 'paris', 'Hôtel Le Six', 'Paris', 3, 100, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('paris-hotel-2', 'paris', 'Pullman Paris Tour Eiffel', 'Paris', 4, 144, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('paris-hotel-3', 'paris', 'Novotel Paris Centre Tour Eiffel', 'Paris', 5, 208, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('istanbul-hotel-1', 'istanbul', 'Sura Hagia Sophia Hotel', 'Istanbul', 3, 105, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('istanbul-hotel-2', 'istanbul', 'CVK Park Bosphorus Hotel Istanbul', 'Istanbul', 4, 151, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('istanbul-hotel-3', 'istanbul', 'Swissôtel The Bosphorus Istanbul', 'Istanbul', 5, 217, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('bali-hotel-1', 'bali', 'AYANA Resort Bali', 'Bali', 3, 110, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('bali-hotel-2', 'bali', 'Alila Seminyak', 'Bali', 4, 158, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('bali-hotel-3', 'bali', 'Maya Ubud Resort & Spa', 'Bali', 5, 226, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('rome-hotel-1', 'rome', 'Hotel Artemide', 'Rome', 3, 115, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('rome-hotel-2', 'rome', 'The Hoxton Rome', 'Rome', 4, 165, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('rome-hotel-3', 'rome', 'NH Collection Roma Fori Imperiali', 'Rome', 5, 235, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('dubai-hotel-1', 'dubai', 'Rove Downtown', 'Dubai', 3, 120, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('dubai-hotel-2', 'dubai', 'Address Downtown', 'Dubai', 4, 172, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('dubai-hotel-3', 'dubai', 'Atlantis The Palm', 'Dubai', 5, 244, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80'),
('maldives-hotel-1', 'maldives', 'Kuramathi Maldives', 'Maldives', 3, 125, 4.2, 'Good value', 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=900&q=80'),
('maldives-hotel-2', 'maldives', 'Meeru Maldives Resort Island', 'Maldives', 4, 179, 4.5, 'Guest favourite', 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=900&q=80'),
('maldives-hotel-3', 'maldives', 'Villa Nautica Paradise Island Resort', 'Maldives', 5, 253, 4.8, 'Premium stay', 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=900&q=80');

INSERT INTO hotel_features (hotel_id, position, feature) VALUES
('hurghada-hotel-1', 0, 'Wi-Fi'),
('hurghada-hotel-1', 1, 'Breakfast option'),
('hurghada-hotel-1', 2, 'Convenient location'),
('hurghada-hotel-2', 0, 'Restaurant'),
('hurghada-hotel-2', 1, 'Wi-Fi'),
('hurghada-hotel-2', 2, 'Guest services'),
('hurghada-hotel-3', 0, 'Pool or leisure facilities'),
('hurghada-hotel-3', 1, 'Restaurant'),
('hurghada-hotel-3', 2, 'Premium stay'),
('cairo-hotel-1', 0, 'Wi-Fi'),
('cairo-hotel-1', 1, 'Breakfast option'),
('cairo-hotel-1', 2, 'Convenient location'),
('cairo-hotel-2', 0, 'Restaurant'),
('cairo-hotel-2', 1, 'Wi-Fi'),
('cairo-hotel-2', 2, 'Guest services'),
('cairo-hotel-3', 0, 'Pool or leisure facilities'),
('cairo-hotel-3', 1, 'Restaurant'),
('cairo-hotel-3', 2, 'Premium stay'),
('luxor-hotel-1', 0, 'Wi-Fi'),
('luxor-hotel-1', 1, 'Breakfast option'),
('luxor-hotel-1', 2, 'Convenient location'),
('luxor-hotel-2', 0, 'Restaurant'),
('luxor-hotel-2', 1, 'Wi-Fi'),
('luxor-hotel-2', 2, 'Guest services'),
('luxor-hotel-3', 0, 'Pool or leisure facilities'),
('luxor-hotel-3', 1, 'Restaurant'),
('luxor-hotel-3', 2, 'Premium stay'),
('sharm-hotel-1', 0, 'Wi-Fi'),
('sharm-hotel-1', 1, 'Breakfast option'),
('sharm-hotel-1', 2, 'Convenient location'),
('sharm-hotel-2', 0, 'Restaurant'),
('sharm-hotel-2', 1, 'Wi-Fi'),
('sharm-hotel-2', 2, 'Guest services'),
('sharm-hotel-3', 0, 'Pool or leisure facilities'),
('sharm-hotel-3', 1, 'Restaurant'),
('sharm-hotel-3', 2, 'Premium stay'),
('alexandria-hotel-1', 0, 'Wi-Fi'),
('alexandria-hotel-1', 1, 'Breakfast option'),
('alexandria-hotel-1', 2, 'Convenient location'),
('alexandria-hotel-2', 0, 'Restaurant'),
('alexandria-hotel-2', 1, 'Wi-Fi'),
('alexandria-hotel-2', 2, 'Guest services'),
('alexandria-hotel-3', 0, 'Pool or leisure facilities'),
('alexandria-hotel-3', 1, 'Restaurant'),
('alexandria-hotel-3', 2, 'Premium stay'),
('aswan-hotel-1', 0, 'Wi-Fi'),
('aswan-hotel-1', 1, 'Breakfast option'),
('aswan-hotel-1', 2, 'Convenient location'),
('aswan-hotel-2', 0, 'Restaurant'),
('aswan-hotel-2', 1, 'Wi-Fi'),
('aswan-hotel-2', 2, 'Guest services'),
('aswan-hotel-3', 0, 'Pool or leisure facilities'),
('aswan-hotel-3', 1, 'Restaurant'),
('aswan-hotel-3', 2, 'Premium stay'),
('dahab-hotel-1', 0, 'Wi-Fi'),
('dahab-hotel-1', 1, 'Breakfast option'),
('dahab-hotel-1', 2, 'Convenient location'),
('dahab-hotel-2', 0, 'Restaurant'),
('dahab-hotel-2', 1, 'Wi-Fi'),
('dahab-hotel-2', 2, 'Guest services'),
('dahab-hotel-3', 0, 'Pool or leisure facilities'),
('dahab-hotel-3', 1, 'Restaurant'),
('dahab-hotel-3', 2, 'Premium stay'),
('paris-hotel-1', 0, 'Wi-Fi'),
('paris-hotel-1', 1, 'Breakfast option'),
('paris-hotel-1', 2, 'Convenient location'),
('paris-hotel-2', 0, 'Restaurant'),
('paris-hotel-2', 1, 'Wi-Fi'),
('paris-hotel-2', 2, 'Guest services'),
('paris-hotel-3', 0, 'Pool or leisure facilities'),
('paris-hotel-3', 1, 'Restaurant'),
('paris-hotel-3', 2, 'Premium stay'),
('istanbul-hotel-1', 0, 'Wi-Fi'),
('istanbul-hotel-1', 1, 'Breakfast option'),
('istanbul-hotel-1', 2, 'Convenient location'),
('istanbul-hotel-2', 0, 'Restaurant'),
('istanbul-hotel-2', 1, 'Wi-Fi'),
('istanbul-hotel-2', 2, 'Guest services'),
('istanbul-hotel-3', 0, 'Pool or leisure facilities'),
('istanbul-hotel-3', 1, 'Restaurant'),
('istanbul-hotel-3', 2, 'Premium stay'),
('bali-hotel-1', 0, 'Wi-Fi'),
('bali-hotel-1', 1, 'Breakfast option'),
('bali-hotel-1', 2, 'Convenient location'),
('bali-hotel-2', 0, 'Restaurant'),
('bali-hotel-2', 1, 'Wi-Fi'),
('bali-hotel-2', 2, 'Guest services'),
('bali-hotel-3', 0, 'Pool or leisure facilities'),
('bali-hotel-3', 1, 'Restaurant'),
('bali-hotel-3', 2, 'Premium stay'),
('rome-hotel-1', 0, 'Wi-Fi'),
('rome-hotel-1', 1, 'Breakfast option'),
('rome-hotel-1', 2, 'Convenient location'),
('rome-hotel-2', 0, 'Restaurant'),
('rome-hotel-2', 1, 'Wi-Fi'),
('rome-hotel-2', 2, 'Guest services'),
('rome-hotel-3', 0, 'Pool or leisure facilities'),
('rome-hotel-3', 1, 'Restaurant'),
('rome-hotel-3', 2, 'Premium stay'),
('dubai-hotel-1', 0, 'Wi-Fi'),
('dubai-hotel-1', 1, 'Breakfast option'),
('dubai-hotel-1', 2, 'Convenient location'),
('dubai-hotel-2', 0, 'Restaurant'),
('dubai-hotel-2', 1, 'Wi-Fi'),
('dubai-hotel-2', 2, 'Guest services'),
('dubai-hotel-3', 0, 'Pool or leisure facilities'),
('dubai-hotel-3', 1, 'Restaurant'),
('dubai-hotel-3', 2, 'Premium stay'),
('maldives-hotel-1', 0, 'Wi-Fi'),
('maldives-hotel-1', 1, 'Breakfast option'),
('maldives-hotel-1', 2, 'Convenient location'),
('maldives-hotel-2', 0, 'Restaurant'),
('maldives-hotel-2', 1, 'Wi-Fi'),
('maldives-hotel-2', 2, 'Guest services'),
('maldives-hotel-3', 0, 'Pool or leisure facilities'),
('maldives-hotel-3', 1, 'Restaurant'),
('maldives-hotel-3', 2, 'Premium stay');

-- A sample saved trip for the demo account, so the Saved places page is not empty.
INSERT INTO trips (user_id, destination_id, flight_id, hotel_id, trip_date, days, travelers, total) VALUES
(1, 'hurghada', 'hurghada-flight-1', 'hurghada-hotel-1', '2027-02-14', 4, 2, 0.00);
INSERT INTO trip_activities (trip_id, day_number, activity_id, position) VALUES
(1, 1, 'hurghada-act-1', 0),
(1, 2, 'hurghada-act-2', 0),
(1, 3, 'hurghada-act-3', 0);

-- Calculate the sample trip total from the same prices the application uses.
UPDATE trips SET total = (
  SELECT f.price * trips.travelers + h.price * trips.days + COALESCE((
    SELECT SUM(a.price) FROM trip_activities ta JOIN activities a ON a.id = ta.activity_id
    WHERE ta.trip_id = trips.id), 0)
  FROM flights f, hotels h WHERE f.id = trips.flight_id AND h.id = trips.hotel_id
) WHERE id = 1;

