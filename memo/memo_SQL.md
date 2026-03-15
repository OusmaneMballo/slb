# =============== Memo SQL ==============







#### ===== Sélection de données ======



###### *-- Tout sélectionner*

###### *SELECT \* FROM Users;*

###### 

###### *-- Sélectionner des colonnes spécifiques*

###### *SELECT FirstName, LastName FROM Users;*

###### 

###### *-- Renommer une colonne (alias)*

###### *SELECT FirstName AS Prenom FROM Users;*







#### ===== Filtres ======



###### *-- Filtrer avec WHERE*

###### *SELECT \* FROM Orders WHERE Status = 'Pending';*

###### 

###### *-- Comparaison*

###### *SELECT \* FROM Products WHERE Price > 100;*

###### 

###### *-- Texte avec LIKE (joker %)*

###### *SELECT \* FROM Customers WHERE Name LIKE 'A%';   -- commence par A*

###### *SELECT \* FROM Customers WHERE Name LIKE '%son'; -- finit par son*

###### 

###### *-- Plusieurs conditions*

###### *SELECT \* FROM Orders WHERE Status = 'Shipped' AND Total > 500;*

###### *SELECT \* FROM Orders WHERE Status IN ('Pending', 'Shipped');*







#### ===== Tri \& Limite ======



###### *-- Trier*

###### *SELECT \* FROM Products ORDER BY Price ASC;   -- croissant*

###### *SELECT \* FROM Products ORDER BY Price DESC;  -- décroissant*

###### 

###### *-- Limiter les résultats*

###### *SELECT \* FROM Customers LIMIT 10;*



###### *-- sans doublon*

###### *SELECT DISTINCT Name*

###### *FROM Students;*





#### ===== Agrégations ======



###### *-- Compter*

###### *SELECT COUNT(\*) FROM Orders;*

###### 

###### *-- Moyenne, somme, min, max*

###### *SELECT AVG(Salary), SUM(Salary), MIN(Salary), MAX(Salary) FROM Employees;*

###### 

###### *-- Grouper*

###### *SELECT Department, COUNT(\*)* 

###### *FROM Employees* 

###### *GROUP BY Department;*

###### 

###### *-- Filtrer après un GROUP BY*

###### *SELECT Department, COUNT(\*)* 

###### *FROM Employees* 

###### *GROUP BY Department*

###### *HAVING COUNT(\*) > 5;*







#### ===== Jointures ======



###### *-- INNER JOIN (match obligatoire dans les 2 tables)*

###### *SELECT Orders.Id, Customers.Name*

###### *FROM Orders*

###### *INNER JOIN Customers ON Orders.CustomerId = Customers.Id;*

###### 

###### *-- LEFT JOIN (tous les clients, même sans commande)*

###### *SELECT Customers.Name, Orders.Id*

###### *FROM Customers*

###### *LEFT JOIN Orders ON Customers.Id = Orders.CustomerId;*

###### 

###### *-- RIGHT JOIN (toutes les commandes, même sans client associé)*

###### *SELECT Customers.Name, Orders.Id*

###### *FROM Customers*

###### *RIGHT JOIN Orders ON Customers.Id = Orders.CustomerId;*







#### ===== Sous-requêtes ======



###### *-- Clients qui ont dépensé plus de 1000*

###### *SELECT Name FROM Customers*

###### *WHERE Id IN (*

######   *SELECT CustomerId FROM Orders WHERE Total > 1000*

###### *);*







#### ===== Mise à jour \& suppression ======



###### *-- Ajouter une donnée*

###### *INSERT INTO Users (FirstName, LastName, Age) VALUES ('Alice', 'Martin', 30);*

###### 

###### *-- Modifier*

###### *UPDATE Users SET Age = 31 WHERE FirstName = 'Alice';*

###### 

###### *-- Supprimer*

###### *DELETE FROM Users WHERE Age < 18;*









#### ===== Relation One-to-One (1 ↔ 1) ======



###### *CREATE TABLE Users (*

######     *UserId INT PRIMARY KEY,*

######     *Name VARCHAR(100)*

###### *);*

###### 

###### *CREATE TABLE Passports (*

######     *PassportId INT PRIMARY KEY,*

######     *UserId INT UNIQUE, -- 🔑 UNIQUE garantit 1 seul passeport par utilisateur*

######     *PassportNumber VARCHAR(50),*

######     *FOREIGN KEY (UserId) REFERENCES Users(UserId)*

###### *);*



###### *SELECT u.Name, p.PassportNumber*

###### *FROM Users u*

###### *INNER JOIN Passports p ON u.UserId = p.UserId;*









#### ===== Relation One-to-Many (1 ↔ ∞) ======



###### *CREATE TABLE Customers (*

######     *CustomerId INT PRIMARY KEY,*

######     *Name VARCHAR(100)*

###### *);*

###### 

###### *CREATE TABLE Orders (*

######     *OrderId INT PRIMARY KEY,*

######     *CustomerId INT,*

######     *OrderDate DATE,*

######     *FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)*

###### *);*



###### *SELECT c.Name, COUNT(o.OrderId) AS NbOrders*

###### *FROM Customers c*

###### *LEFT JOIN Orders o ON c.CustomerId = o.CustomerId*

###### *GROUP BY c.Name;*







#### ===== Relation Many-to-Many(∞ ↔ ∞) ======



###### *CREATE TABLE Students (*

######     *StudentId INT PRIMARY KEY,*

######     *Name VARCHAR(100)*

###### *);*

###### 

###### *CREATE TABLE Courses (*

######     *CourseId INT PRIMARY KEY,*

######     *Title VARCHAR(100)*

###### *);*

###### 

###### *-- Table de liaison*

###### *CREATE TABLE StudentCourses (*

######     *StudentId INT,*

######     *CourseId INT,*

######     *PRIMARY KEY (StudentId, CourseId),*

######     *FOREIGN KEY (StudentId) REFERENCES Students(StudentId),*

######     *FOREIGN KEY (CourseId) REFERENCES Courses(CourseId)*

###### *);*



###### *//Lister tous les étudiants avec leurs cours*

###### *SELECT s.Name AS Student, c.Title AS Course*

###### *FROM Students s*

###### *INNER JOIN StudentCourses sc ON s.StudentId = sc.StudentId*

###### *INNER JOIN Courses c ON sc.CourseId = c.CourseId;*

###### 

###### *//Lister tous les cours avec leurs étudiants (même logique)*

###### *SELECT c.Title AS Course, s.Name AS Student*

###### *FROM Courses c*

###### *INNER JOIN StudentCourses sc ON c.CourseId = sc.CourseId*

###### *INNER JOIN Students s ON sc.StudentId = s.StudentId;*

###### 

###### *//Trouver combien d’étudiants suivent chaque cours*

###### *SELECT c.Title, COUNT(s.StudentId) AS NbStudents*

###### *FROM Courses c*

###### *LEFT JOIN StudentCourses sc ON c.CourseId = sc.CourseId*

###### *LEFT JOIN Students s ON sc.StudentId = s.StudentId*

###### *GROUP BY c.Title;*







###### *SELECT s.Name, c.Title AS Course*

###### *FROM Students s*

###### *LEFT JOIN StudentCourses sc ON s.StudentId = sc.StudentId*

###### *LEFT JOIN Courses c ON sc.CourseId = c.CourseId ORDER BY s.Name, c.Title;*



