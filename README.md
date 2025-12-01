# 📌  CRUD Operations – Console App (C#)

This project is a simple **Console-based CRUD application** built using **C#** and **Object-Oriented Programming (OOP)**.  
The system manages a list of users where you can **Add, Update, Delete, and View** all users.

The project also includes **input validation**, such as **email format validation** and **Egyptian phone number validation**.

---

## 🚀 Features

### ✔ Add User  
- Validates required fields  
- Valid email format  
- Valid Egyptian phone number  
- Prevents duplicate phone numbers  

### ✔ Update User  
- Update Name / Email / Phone  
- Validates updated fields  
- Checks duplicates for phone number  

### ✔ Delete User  
- Deletes a user by phone number  

### ✔ View All Users  
- Prints all users in a clean, formatted way  

### ✔ Strong Validations  
Provided by `ValidationHelper`:
- `IsRequired()`  
- `IsValidEmail()`  
- `IsValidPhone()` (Egyptian format)  

---

## 🛠 Technologies Used
- C#
- .NET Console Application
- Object-Oriented Programming (OOP)
- Regular Expressions (Regex)

---

## 📘 How the App Works

When the application starts, the user is presented with the following interactive menu:

```text
===== MENU =====
1- Add User
2- Update User
3- Delete User
4- Print All Users
5- Exit
Choose:

Each option in the menu triggers a specific action inside the `UserService` class:
🔹 1. Add User

      This option allows you to add a new user to the system.
      The program will:
      
      Ask for Name, Email, and Phone Number
      
      Validate all inputs
      
      Ensure the phone number is unique
      
      Add the user to the list if everything is valid

🔹 2. Update User

      Used to update an existing user's information.
      Steps:
      
      The app asks for the phone number of the user you want to modify
      
      If the user exists, a submenu appears:
      
      1- Edit Name
      2- Edit Email
      3- Edit Phone
      
      
      The selected field is updated after full validation
      
      Duplicate phone numbers are not allowed

🔹 3. Delete User

      This option removes a user based on their phone number:
      
      If the user exists → they are deleted
      
      If not → “User not found” message appears

🔹 4. Print All Users

      Displays all existing users in a clean and formatted way:
      
      Shows user number
      
      Shows name, email, and phone
      
      If no users exist → shows “No users found.”

🔹 5. Exit

      Stops the application and ends the program loop.
      
      The application keeps running in a continuous loop until Exit is selected.
