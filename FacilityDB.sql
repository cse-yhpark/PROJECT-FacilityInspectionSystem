CREATE DATABASE FacilityDB;
USE FacilityDB;

CREATE TABLE Facility (
    id INT AUTO_INCREMENT PRIMARY KEY,
    facility_name VARCHAR(50) NOT NULL,
    manager VARCHAR(50),
    facility_type VARCHAR(30),
    status VARCHAR(20),
    check_date DATE
);