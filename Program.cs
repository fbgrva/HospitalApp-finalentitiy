using HospitalApp.DBContextHospital;
using HospitalApp.Entities;
using HospitalApp.Services.Abstracts;
using HospitalApp.Services.Concretes;
using HospitalApp.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

var dbContext = new HospitalDbContext();

var serviceCollection = new ServiceCollection();

var emailService = new EmailService(
    smtpServer: "smtp.gmail.com",
    smtpPort: 587,
    smtpUsername: "fatimebagirovaa27@gmail.com",
    smtpPassword: "qptd gkyg nhmo duhr"
);

var otpService = new OTPService();

serviceCollection.AddSingleton(emailService);
serviceCollection.AddSingleton(otpService);
serviceCollection.AddSingleton(dbContext);

serviceCollection.AddScoped<IUserService, UserService>();
serviceCollection.AddScoped<IPatientService, PatientService>();
serviceCollection.AddScoped<IDoctorService, DoctorService>();
serviceCollection.AddScoped<IDepartmentService, DepartmentService>();
serviceCollection.AddScoped<IAppointmentService, AppointmentService>();
serviceCollection.AddScoped<IMedicalRecordService, MedicalRecordService>();

var serviceProvider = serviceCollection.BuildServiceProvider();

try
{
  
    dbContext.Database.Migrate();
}
catch (Exception ex)
{
    Console.WriteLine($"Database error: {ex.Message}");
    return;
}

var userService = serviceProvider.GetService<IUserService>();
var patientService = serviceProvider.GetService<IPatientService>();
var doctorService = serviceProvider.GetService<IDoctorService>();
var departmentService = serviceProvider.GetService<IDepartmentService>();
var appointmentService = serviceProvider.GetService<IAppointmentService>();
var medicalRecordService = serviceProvider.GetService<IMedicalRecordService>();

Console.WriteLine("====================================");
Console.WriteLine("   HOSPITAL MANAGEMENT SYSTEM ");
Console.WriteLine("====================================");

User currentUser = null;

while (currentUser == null)
{
    Console.WriteLine("1. Register");
    Console.WriteLine("2. Login");
    Console.WriteLine("3. Exit");
    Console.Write("Your choice: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            currentUser = await RegisterUser(userService);
            break;
        case "2":
            currentUser = await LoginUser(userService);
            break;
        case "3":
            Console.WriteLine("Exiting system...");
            return;
        default:
            Console.WriteLine("Wrong choice!");
            break;
    }
}

ClearScreen();
Console.WriteLine($"\n Welcome, {currentUser.Name} {currentUser.Surname}!");

while (true)
{
    Console.Clear();

    Console.WriteLine("\nMAIN MENU:");
    Console.WriteLine("1. User Operations");
    Console.WriteLine("2. Doctor Operations");
    Console.WriteLine("3. Department Operations");
    Console.WriteLine("4. Appointment Operations");
    Console.WriteLine("5. Medical Record Operations");
    Console.WriteLine("6. Exit");
    Console.Write("Your choice: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ClearScreen();
            await UserOperationsMenu(userService, patientService, currentUser);
            ClearScreen();
            break;
        case "2":
            ClearScreen();
            await DoctorOperationsMenu(doctorService, departmentService, userService);
            ClearScreen();
            break;
        case "3":
            ClearScreen();
            await DepartmentOperationsMenu(departmentService);
            ClearScreen();
            break;
        case "4":
            ClearScreen();
            await AppointmentOperationsMenu(appointmentService, patientService, doctorService);
            ClearScreen();
            break;
        case "5":
            ClearScreen();
            await MedicalRecordOperationsMenu(medicalRecordService, patientService, doctorService);
            ClearScreen();
            break;
        case "6":
            Console.WriteLine("Exiting system...");
            return;
        default:
            Console.WriteLine("Wrong choice!");
            break;
    }
}


void ClearScreen()
{
    Console.Clear();
    Console.WriteLine("====================================");
    Console.WriteLine("   HOSPITAL MANAGEMENT SYSTEM ");
    Console.WriteLine("====================================");
}


bool IsValidEmail(string email)
{
    if (string.IsNullOrWhiteSpace(email))
        return false;

    try
    {
        var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        return regex.IsMatch(email);
    }
    catch
    {
        return false;
    }
}

bool IsValidPassword(string password)
{
    return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
}

string GetValidEmail()
{
    string email;
    while (true)
    {
        Console.Write("Email: ");
        email = Console.ReadLine();

        if (IsValidEmail(email))
        {
            break;
        }
        else
        {
            Console.WriteLine("Error: Please enter valid email format (example@gmail.com)");
        }
    }
    return email;
}

string GetValidPassword()
{
    string password;
    while (true)
    {
        Console.Write("Password (min 6 characters): ");
        password = Console.ReadLine();

        if (IsValidPassword(password))
        {
            break;
        }
        else
        {
            Console.WriteLine("Error: Password must be at least 6 characters!");
        }
    }
    return password;
}

async Task<User> RegisterUser(IUserService userService)
{
    try
    {
        Console.Clear();
        Console.WriteLine("\n=== NEW USER REGISTRATION ===");

        Console.Write("Name: ");
        var name = Console.ReadLine();

        Console.Write("Surname: ");
        var surname = Console.ReadLine();

        Console.Write("Username: ");
        var username = Console.ReadLine();


        var email = GetValidEmail();


        var password = GetValidPassword();

        var user = new User
        {
            Name = name,
            Surname = surname,
            Username = username,
            Email = email
        };

        var registeredUser = userService.Register(user, password);

        Console.WriteLine("Registration completed successfully!");
        Console.WriteLine("OTP code: " + registeredUser.OTP);

        Console.Write("Enter OTP code: ");
        var otp = Console.ReadLine();

        if (userService.VerifyEmail(email, otp))
        {
            Console.WriteLine("Email verified successfully!");
            return registeredUser;
        }
        else
        {
            Console.WriteLine("Wrong OTP code!");
            return null;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
        return null;
    }
}

async Task<User> LoginUser(IUserService userService)
{
    try
    {
        Console.Clear();
        Console.WriteLine("\n=== SYSTEM LOGIN ===");

        Console.Write("Username: ");
        var username = Console.ReadLine();


        var password = GetValidPassword();

        var user = userService.Login(username, password);

        Console.WriteLine($" Login successful!");
        return user;
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
        return null;
    }
}

async Task ChangePassword(IUserService userService, int userId)
{
    try
    {
       
        Console.WriteLine("\n=== PASSWORD UPDATE ===");

        Console.Write("Old password: ");
        var oldPassword = Console.ReadLine();


        var newPassword = GetValidPassword();

        if (userService.ChangePassword(userId, oldPassword, newPassword))
        {
            Console.WriteLine("Password changed successfully!");
        }
        else
        {
            Console.WriteLine("Password not changed!");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

void ShowUserProfile(User user)
{
    Console.WriteLine("\n=== PROFILE INFORMATION ===");
    Console.WriteLine($"Name: {user.Name}");
    Console.WriteLine($"Surname: {user.Surname}");
    Console.WriteLine($"Username: {user.Username}");
    Console.WriteLine($"Email: {user.Email}");
}

async Task RegisterPatient(IPatientService patientService, IUserService userService)
{
    try
    {
        Console.Clear();
        Console.WriteLine("\n=== PATIENT REGISTRATION ===");

        var users = userService.GetAll();
        Console.WriteLine("\nAvailable Users:");
        foreach (var user in users)
        {
            Console.WriteLine($"ID: {user.Id}, Name: {user.Name} {user.Surname}");
        }

        Console.Write("User ID: ");
        int userId = int.Parse(Console.ReadLine());

        Console.Write("Address: ");
        var address = Console.ReadLine();

        Console.Write("Phone: ");
        var phone = Console.ReadLine();

        Console.Write("Birth date (yyyy-mm-dd): ");
        var dob = DateTime.Parse(Console.ReadLine());

        Console.Write("Gender: ");
        var gender = Console.ReadLine();

        var patient = new Patient
        {
            UserId = userId,
            Address = address,
            PhoneNumber = phone,
            DateOfBirth = dob,
            Gender = gender
        };

        var result = patientService.Add(patient);
        Console.WriteLine($" Patient registered successfully! ID: {result.Id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task AddDoctor(IDoctorService doctorService, IDepartmentService departmentService, IUserService userService)
{
    try
    {
        ;
        Console.WriteLine("\n=== NEW DOCTOR ===");

        var users = userService.GetAll();
        Console.WriteLine("\nAvailable Users:");
        foreach (var user in users)
        {
            Console.WriteLine($"ID: {user.Id}, Name: {user.Name} {user.Surname}");
        }

        Console.Write("User ID: ");
        int userId = int.Parse(Console.ReadLine());

        var departments = departmentService.GetAll();
        Console.WriteLine("\nAvailable Departments:");
        foreach (var dept in departments)
        {
            Console.WriteLine($"ID: {dept.Id}, Name: {dept.Name}");
        }

        Console.Write("Department ID: ");
        int departmentId = int.Parse(Console.ReadLine());

        Console.Write("Specialization: ");
        var specialization = Console.ReadLine();

        Console.Write("Experience (years): ");
        int experience = int.Parse(Console.ReadLine());

        var doctor = new Doctor
        {
            UserId = userId,
            Specialization = specialization,
            Experience = experience,
            DepartmentId = departmentId
        };

        var result = doctorService.Add(doctor);
        Console.WriteLine($" Doctor added successfully! ID: {result.Id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task AddDepartment(IDepartmentService departmentService)
{
    try
    {
        
        Console.WriteLine("\n=== NEW DEPARTMENT ===");

        Console.Write("Department name: ");
        var name = Console.ReadLine();

        Console.Write("Description: ");
        var description = Console.ReadLine();

        var department = new Department
        {
            Name = name,
            Description = description
        };

        var result = departmentService.Add(department);
        Console.WriteLine($" Department added successfully! ID: {result.Id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task AddAppointment(IAppointmentService appointmentService, IPatientService patientService, IDoctorService doctorService)
{
    try
    {
        
        Console.WriteLine("\n=== NEW APPOINTMENT ===");

        var patients = patientService.GetAll();
        Console.WriteLine("\nAvailable Patients:");
        foreach (var patient in patients)
        {
            Console.WriteLine($"ID: {patient.Id}, Name: {patient.User.Name} {patient.User.Surname}");
        }

        Console.Write("Patient ID: ");
        int patientId = int.Parse(Console.ReadLine());

        var doctors = doctorService.GetAll();
        Console.WriteLine("\nAvailable Doctors:");
        foreach (var doctor in doctors)
        {
            Console.WriteLine($"ID: {doctor.Id}, Name: {doctor.User.Name} {doctor.User.Surname}");
        }

        Console.Write("Doctor ID: ");
        int doctorId = int.Parse(Console.ReadLine());

        Console.Write("Appointment date (yyyy-mm-dd HH:mm): ");
        var appointmentDate = DateTime.Parse(Console.ReadLine());

        var appointment = new Appointment
        {
            PatientId = patientId,
            DoctorId = doctorId,
            AppointmentDate = appointmentDate,
            Status = "Scheduled"
        };

        var result = appointmentService.Add(appointment);
        Console.WriteLine($" Appointment added successfully! ID: {result.Id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task AddMedicalRecord(IMedicalRecordService medicalRecordService, IPatientService patientService, IDoctorService doctorService)
{
    try
    {
        
        Console.WriteLine("\n=== NEW MEDICAL RECORD ===");

        var patients = patientService.GetAll();
        Console.WriteLine("\nAvailable Patients:");
        foreach (var patient in patients)
        {
            Console.WriteLine($"ID: {patient.Id}, Name: {patient.User.Name} {patient.User.Surname}");
        }

        Console.Write("Patient ID: ");
        int patientId = int.Parse(Console.ReadLine());

        var doctors = doctorService.GetAll();
        Console.WriteLine("\nAvailable Doctors:");
        foreach (var doctor in doctors)
        {
            Console.WriteLine($"ID: {doctor.Id}, Name: {doctor.User.Name} {doctor.User.Surname}");
        }

        Console.Write("Doctor ID: ");
        int doctorId = int.Parse(Console.ReadLine());

        Console.Write("Diagnosis: ");
        var diagnosis = Console.ReadLine();

        Console.Write("Treatment: ");
        var treatment = Console.ReadLine();

        var medicalRecord = new MedicalRecord
        {
            PatientId = patientId,
            DoctorId = doctorId,
            Diagnosis = diagnosis,
            Treatment = treatment,
            RecordDate = DateTime.Now
        };

        var result = medicalRecordService.Add(medicalRecord);
        Console.WriteLine($" Medical record added successfully! ID: {result.Id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task GetAllDoctors(IDoctorService doctorService)
{
    try
    {
        
        var doctors = doctorService.GetAll();
        Console.WriteLine("\n=== ALL DOCTORS ===");
        foreach (var doctor in doctors)
        {
            Console.WriteLine($"ID: {doctor.Id}, Name: {doctor.User.Name} {doctor.User.Surname}, Specialization: {doctor.Specialization}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task GetAllDepartments(IDepartmentService departmentService)
{
    try
    {
        
        var departments = departmentService.GetAll();
        Console.WriteLine("\n=== ALL DEPARTMENTS ===");
        foreach (var department in departments)
        {
            Console.WriteLine($"ID: {department.Id}, Name: {department.Name}, Description: {department.Description}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task GetAllAppointments(IAppointmentService appointmentService)
{
    try
    {
        
        var appointments = appointmentService.GetAll();
        Console.WriteLine("\n=== ALL APPOINTMENTS ===");
        foreach (var appointment in appointments)
        {
            Console.WriteLine($"ID: {appointment.Id}, Patient ID: {appointment.PatientId}, Doctor ID: {appointment.DoctorId}, Date: {appointment.AppointmentDate}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

async Task GetAllMedicalRecords(IMedicalRecordService medicalRecordService)
{
    try
    {
        
        var records = medicalRecordService.GetAll();
        Console.WriteLine("\n=== ALL MEDICAL RECORDS ===");
        foreach (var record in records)
        {
            Console.WriteLine($"ID: {record.Id}, Patient ID: {record.PatientId}, Doctor ID: {record.DoctorId}, Diagnosis: {record.Diagnosis}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task DeleteDoctor(IDoctorService doctorService)
{
    try
    {
        
        Console.Write("Doctor ID to delete: ");
        int id = int.Parse(Console.ReadLine());
        doctorService.Delete(id);
        Console.WriteLine(" Doctor deleted successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task DeleteDepartment(IDepartmentService departmentService)
{
    try
    {
        Console.Write("Department ID to delete: ");
        int id = int.Parse(Console.ReadLine());
        departmentService.Delete(id);
        Console.WriteLine(" Department deleted successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task DeleteAppointment(IAppointmentService appointmentService)
{
    try
    {
        Console.Write("Appointment ID to delete: ");
        int id = int.Parse(Console.ReadLine());
        appointmentService.Delete(id);
        Console.WriteLine(" Appointment deleted successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

async Task DeleteMedicalRecord(IMedicalRecordService medicalRecordService)
{
    try
    {
        Console.Write("Medical record ID to delete: ");
        int id = int.Parse(Console.ReadLine());
        medicalRecordService.Delete(id);
        Console.WriteLine(" Medical record deleted successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error: {ex.Message}");
    }
}

async Task UserOperationsMenu(IUserService userService, IPatientService patientService, User user)
{
    while (true)
    {
        
        Console.WriteLine("\n USER OPERATIONS:");
        Console.WriteLine("1. Patient Registration");
        Console.WriteLine("2. Change Password");
        Console.WriteLine("3. Profile Information");
        Console.WriteLine("4. Back");
        Console.Write("Your choice: ");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                await RegisterPatient(patientService, userService);
                break;
            case "2":
                await ChangePassword(userService, user.Id);
                break;
            case "3":
                ShowUserProfile(user);
                break;
            case "4":
                return;
            default:
                Console.WriteLine("Wrong choice!");
                break;
        }
    }
}

async Task DoctorOperationsMenu(IDoctorService doctorService, IDepartmentService departmentService, IUserService userService)
{
    while (true)
    {
        
        Console.WriteLine("\n DOCTOR OPERATIONS:");
        Console.WriteLine("1. All Doctors");
        Console.WriteLine("2. Add Doctor");
        Console.WriteLine("3. Delete Doctor");
        Console.WriteLine("4. Back");
        Console.Write("Your choice: ");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                await GetAllDoctors(doctorService);
                break;
            case "2":
                await AddDoctor(doctorService, departmentService, userService);
                break;
            case "3":
                await DeleteDoctor(doctorService);
                break;
            case "4":
                return;
            default:
                Console.WriteLine("Wrong choice!");
                break;
        }
    }
}

async Task DepartmentOperationsMenu(IDepartmentService departmentService)
{
    while (true)
    {

        Console.WriteLine("\n DEPARTMENT OPERATIONS:");
        Console.WriteLine("1. All Departments");
        Console.WriteLine("2. Add Department");
        Console.WriteLine("3. Delete Department");
        Console.WriteLine("4. Back");
        Console.Write("Your choice: ");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                await GetAllDepartments(departmentService);
                break;
            case "2":
                await AddDepartment(departmentService);
                break;
            case "3":
                await DeleteDepartment(departmentService);
                break;
            case "4":
                return;
            default:
                Console.WriteLine("Wrong choice!");
                break;
        }
    }
}

async Task AppointmentOperationsMenu(IAppointmentService appointmentService, IPatientService patientService, IDoctorService doctorService)
{
    while (true)
    {
        Console.WriteLine("\n APPOINTMENT OPERATIONS:");
        Console.WriteLine("1. All Appointments");
        Console.WriteLine("2. Add Appointment");
        Console.WriteLine("3. Delete Appointment");
        Console.WriteLine("4. Back");
        Console.Write("Your choice: ");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                await GetAllAppointments(appointmentService);
                break;
            case "2":
                await AddAppointment(appointmentService, patientService, doctorService);
                break;
            case "3":
                await DeleteAppointment(appointmentService);
                break;
            case "4":
                return;
            default:
                Console.WriteLine("Wrong choice!");
                break;
        }
    }
}

async Task MedicalRecordOperationsMenu(IMedicalRecordService medicalRecordService, IPatientService patientService, IDoctorService doctorService)
{
    while (true)
    {
        Console.WriteLine("\n MEDICAL RECORD OPERATIONS:");
        Console.WriteLine("1. All Medical Records");
        Console.WriteLine("2. Add Medical Record");
        Console.WriteLine("3. Delete Medical Record");
        Console.WriteLine("4. Back");
        Console.Write("Your choice: ");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                await GetAllMedicalRecords(medicalRecordService);
                break;
            case "2":
                await AddMedicalRecord(medicalRecordService, patientService, doctorService);
                break;
            case "3":
                await DeleteMedicalRecord(medicalRecordService);
                break;
            case "4":
                return;
            default:
                Console.WriteLine("Wrong choice!");
                break;
        }
    }
}