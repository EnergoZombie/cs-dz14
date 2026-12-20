namespace dz14
{
    internal class Program
    {

        class Employee
        {
            public string Name { get; set; } = "Name";
            public string Position { get; set; } = "Position";
            public string Phone { get; set; } = "Phone";
            public string Email { get; set; } = "Email";
            public int Salary { get; set; } = 0;

            public override string ToString()
            {
                return $"{Name} | {Position} | Salary: {Salary} | {Phone} | {Email}";
            }
        }

        class Company
        {
            public string Name { get; set; } = "Company";
            public DateTime CreationDate { get; set; }
            public string BusinessType { get; set; } = "Business Type";
            public string Director { get; set; } = "Director";
            public int EmployeeCount { get; set; } = 0;
            public string Address { get; set; } = "Address";
            public Employee[]? Employees { get; set; } = null;


            public override string ToString()
            {
                return $"{Name} | {BusinessType} | {Director} | {Address} | Employees: {EmployeeCount} | {CreationDate.ToShortDateString()}";
            }
        }

        static void Main(string[] args)
        {
            Company[] companies = new Company[]
            {
                new Company()
                {
                    Name = "ARW", BusinessType = "IT",
                    Director = "John Black", EmployeeCount = 112,
                    Address = "New York", CreationDate = Convert.ToDateTime("12.04.2020"),
                    Employees = new Employee[]
                    {
                        new Employee
                        {
                            Name = "Diana",
                            Position = "Manager",
                            Phone = "13 456 643 758",
                            Email = "DianaL@gmail.com",
                            Salary = 45000
                        },
                        new Employee
                        {
                            Name = "Dylan",
                            Position = "Programmer",
                            Phone = "23 426 618 958",
                            Email = "Dillon3455@gmail.com",
                            Salary = 32000
                        },
                        new Employee
                        {
                            Name = "John",
                            Position = "Programmer",
                            Phone = "23 446 443 588",
                            Email = "JohnH@gmail.com",
                            Salary = 30000
                        }
                    }
                },
                new Company()
                {
                    Name = "Foody", BusinessType = "Store",
                    Director = "Alex White", EmployeeCount = 342,
                    Address = "London", CreationDate = Convert.ToDateTime("23.06.2011"),
                    Employees = new Employee[]
                    {
                        new Employee
                        {
                            Name = "Lionel",
                            Position = "Manager",
                            Phone = "23 293 554 023",
                            Email = "DiLionel@gmail.com",
                            Salary = 40000
                        },
                        new Employee
                        {
                            Name = "Fiona",
                            Position = "idk",
                            Phone = "46 97 205 052",
                            Email = "Fiona2344@gmail.com",
                            Salary = 37000
                        },
                        new Employee
                        {
                            Name = "Johnny",
                            Position = "idk",
                            Phone = "48 023 482 852",
                            Email = "Jo834@gmail.com",
                            Salary = 23000
                        }
                    }
                },
                new Company()
                {
                    Name = "Marketing Company 1", BusinessType = "Marketing",
                    Director = "Dylan Smith", EmployeeCount = 130,
                    Address = "Paris", CreationDate = Convert.ToDateTime("30.05.2017"),
                    Employees = new Employee[]
                    {
                        new Employee
                        {
                            Name = "Leon",
                            Position = "Manager",
                            Phone = "56 293 554 023",
                            Email = "Leonel@gmail.com",
                            Salary = 34500
                        },
                        new Employee
                        {
                            Name = "Gregor",
                            Position = "idk",
                            Phone = "46 97 205 052",
                            Email = "DiGre1998@gmail.com",
                            Salary = 37000
                        },
                        new Employee
                        {
                            Name = "Joseph",
                            Position = "idk",
                            Phone = "23 023 482 852",
                            Email = "Jojo1995@gmail.com",
                            Salary = 40000
                        }
                    }
                },
                new Company()
                {
                    Name = "Car washing Company", BusinessType = "Car wash",
                    Director = "Skyler White", EmployeeCount = 50,
                    Address = "New Mexico", CreationDate = Convert.ToDateTime("23.09.2009")
                },
                new Company()
                {
                    Name = "Crunchy Food", BusinessType = "Restaurant",
                    Director = "Jimmy Smith", EmployeeCount = 47,
                    Address = "California", CreationDate = Convert.ToDateTime("23.06.2025")
                },
                new Company()
                {
                    Name = "New White", BusinessType = "IT",
                    Director = "Johnny Black", EmployeeCount = 250,
                    Address = "California", CreationDate = DateTime.Today.AddDays(-123)
                }
            };
            var allCompanies = companies.ToList();
            Console.WriteLine($"All companies:\n{string.Join("\n", allCompanies)}\n");
            var foodCompanies = companies.Where(c => c.Name.ToLower().Contains("food"));
            Console.WriteLine($"All companies with food in name:\n{string.Join("\n", foodCompanies)}\n");
            var markCompanies = companies.Where(c => c.BusinessType == "Marketing");
            Console.WriteLine($"All marketing companies:\n{string.Join("\n", markCompanies)}\n");
            var markOrITCompanies = companies.Where(c => c.BusinessType == "Marketing" || c.BusinessType == "IT");
            Console.WriteLine($"All marketing and IT companies:\n{string.Join("\n", markOrITCompanies)}\n");
            var hundredEmpCompanies = companies.Where(c => c.EmployeeCount > 100);
            Console.WriteLine($"All companies with more than 100 employees:\n{string.Join("\n", hundredEmpCompanies)}\n");
            var oneToThreeHundredEmpCompanies = companies.Where(c => c.EmployeeCount > 100 && c.EmployeeCount < 300);
            Console.WriteLine($"All companies from 100 to 300 employees:\n{string.Join("\n", oneToThreeHundredEmpCompanies)}\n");
            var londonCompanies = companies.Where(c => c.Address == "London");
            Console.WriteLine($"All companies in London:\n{string.Join("\n", londonCompanies)}\n");
            var whiteCompanies = companies.Where(c => c.Director.Contains("White"));
            Console.WriteLine($"All companies with director's surname 'White':\n{string.Join("\n", whiteCompanies)}\n");
            var twoYearsCompanies = companies.Where(c => c.CreationDate < DateTime.Today.AddYears(-2));
            Console.WriteLine($"All companies created more than 2 year ago:\n{string.Join("\n", twoYearsCompanies)}\n");
            var daysCompanies = companies.Where(c => c.CreationDate == DateTime.Today.AddDays(-123));
            Console.WriteLine($"All companies that created 123 days ago:\n{string.Join("\n", daysCompanies)}\n");
            var whiteBlackCompanies = companies.Where(c => c.Name.Contains("White") && c.Director.Contains("Black"));
            Console.WriteLine($"All companies with 'White' in name and 'Black' in director's surname:\n{string.Join("\n", whiteBlackCompanies)}\n");

            Console.Write("\n\nEnter company name: ");
            string n = Console.ReadLine();
            var targetCompany = companies.FirstOrDefault(c => c.Name == n);
            var alltEmployees = targetCompany.Employees.ToList();
            Console.WriteLine($"All employees of {targetCompany.Name}:\n{string.Join("\n", alltEmployees)}\n");
            Console.Write("Enter salary: ");
            int s = Convert.ToInt32(Console.ReadLine());
            var tsEmployees = targetCompany.Employees.Where(e => e.Salary >= s);
            Console.WriteLine($"All employees of {targetCompany.Name} with salary bigger than {s}:\n{string.Join("\n", tsEmployees)}\n");

            var compWithEmp = companies.Where(c => c.Employees != null);

            var managerEmployees = compWithEmp.SelectMany(c => c.Employees).Where(e => e.Position == "Manager");
            Console.WriteLine($"All employees with position 'Manager':\n{string.Join("\n", managerEmployees)}\n");
            var phoneEmployees = compWithEmp.SelectMany(c => c.Employees).Where(e => e.Phone.StartsWith("23"));
            Console.WriteLine($"All employees with phone that starts with '23':\n{string.Join("\n", phoneEmployees)}\n");
            var emailEmployees = compWithEmp.SelectMany(c => c.Employees).Where(e => e.Email.ToLower().StartsWith("di"));
            Console.WriteLine($"All employees with email that starts with 'di':\n{string.Join("\n", emailEmployees)}\n");
            var lionelEmployees = compWithEmp.SelectMany(c => c.Employees).Where(e => e.Name.Contains("Lionel"));
            Console.WriteLine($"All employees with name 'Lionel':\n{string.Join("\n", lionelEmployees)}\n");
        }
    }
}
