using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using LearnX.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Diagnostics;
using System.Text.Json;

namespace LearnX.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                var courses = GetCourses();

                return View(courses);
            }
            return RedirectToAction("Login");
        }


        private List<Course> GetCourses()
        {
            List<Course> Courses = new List<Course>();
            string filePath = Path.Combine(_env.ContentRootPath, "Excel", "CourseData.xlsx");
            if (System.IO.File.Exists(filePath))
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var workbook = new XLWorkbook(fs))
                {
                    var worksheet = workbook.Worksheet(1);
                    var usedRange = worksheet.RangeUsed();

                    if (usedRange != null)
                    {
                        var rows = usedRange.RowsUsed().Skip(1);
                        foreach (var row in rows)
                        {

                            Courses.Add(new Course
                            {
                                CourseId = row.Cell(1).GetValue<int>(),
                                CourseName = row.Cell(2).GetValue<string>(),
                                CourseDescription = row.Cell(3).GetValue<string>()?.Trim(),
                                CourseImageURL = row.Cell(4).GetValue<string>()?.Trim(),
                                CourseRating = row.Cell(5).GetValue<string>()?.Trim(),
                                CourseDuration = row.Cell(6).GetValue<int>(),
                                CourseDifficulty = row.Cell(7).GetValue<string>()?.Trim(),
                                EnrolledStudentsCount = row.Cell(8).GetValue<int>(),
                                CourseOverview = row.Cell(9).GetValue<string>()?.Trim(),
                                YoutubeLink = row.Cell(10).GetValue<string>()?.Trim(),
                                NotesLink = row.Cell(11).GetValue<string>()?.Trim()
                            });


                        }
                    }
                }
            }
            return Courses;
        }

        [HttpGet]
        public IActionResult FilterCourses(string searchTerm)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return Unauthorized();
            }

            var allCourses = GetCourses();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return PartialView("_CoursesPartial", allCourses);
            }

            var filteredCourses = allCourses
                .Where(c => c.CourseName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return PartialView("_CoursesPartial", filteredCourses);
        }

        public IActionResult CourseView(int id)
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                var selectedCourse = GetCourses().FirstOrDefault(x => x.CourseId == id);
                if (selectedCourse == null) return NotFound();
                var viewModel = new CourseFeedbackViewModel
                {
                    CourseData = selectedCourse,
                };
                return View(viewModel);
            }
            return RedirectToAction("Login");

        }

   
        [HttpGet]
        public IActionResult AddCoursePartial()
        {
            var folderPath1 = Path.Combine(_env.WebRootPath, "Images-left");
            var imageFiles = Directory.GetFiles(folderPath1)
                                      .Select(Path.GetFileName)
                                      .ToList();

            ViewBag.ImageList = new SelectList(imageFiles);
            return PartialView("_AddCoursePartial");
        }


        private readonly IWebHostEnvironment _env;

        public HomeController(IWebHostEnvironment env)
        {
            _env = env;
        }


        [HttpPost]
        public IActionResult AddCourse(Course c)
        {
            
            try
            {
                string folderPath = Path.Combine(_env.ContentRootPath, "Excel");
                Directory.CreateDirectory(folderPath);

                string filePath = Path.Combine(folderPath, "CourseData.xlsx");

                using var workbook = System.IO.File.Exists(filePath)
                    ? new XLWorkbook(filePath)
                    : new XLWorkbook();

                var worksheet = workbook.Worksheets.FirstOrDefault()
                                ?? workbook.AddWorksheet("Submissions");
                
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var workbook1 = new XLWorkbook(fs))
                {
                    var worksheet1 = workbook1.Worksheet(1);
                    var usedRange = worksheet.RangeUsed();
                    var isMatch = false;
                    if (usedRange != null)
                    {
                        var rows = usedRange.RowsUsed().Skip(1);
                        foreach (var row in rows)
                        {
                            string CourseNameFromExcel = row.Cell(2).GetValue<string>()?.Trim();

                            if (CourseNameFromExcel == c.CourseName)
                            {
                                isMatch = true;
                                break;
                            }
                        }
                        if (isMatch)
                        {
                            return Json(new { success = false, message = "Course already present." });
                        }
                    }
                }

                int nextRow = (worksheet.LastRowUsed()?.RowNumber() ?? 1) + 1;

                worksheet.Cell(nextRow, 1).Value = (worksheet.LastRowUsed()?.RowNumber() ?? 1);
                worksheet.Cell(nextRow, 2).Value = c.CourseName;
                worksheet.Cell(nextRow, 3).Value = c.CourseDescription;
                worksheet.Cell(nextRow, 4).Value = "/Images/" + c.CourseImageURL;
                worksheet.Cell(nextRow, 5).Value = c.CourseRating;
                worksheet.Cell(nextRow, 6).Value = c.CourseDuration;
                worksheet.Cell(nextRow, 7).Value = c.CourseDifficulty;
                worksheet.Cell(nextRow, 8).Value = c.EnrolledStudentsCount;
                worksheet.Cell(nextRow, 9).Value = c.CourseOverview;
                worksheet.Cell(nextRow, 10).Value = c.YoutubeLink;
                worksheet.Cell(nextRow, 11).Value = c.NotesLink;

                workbook.SaveAs(filePath);

                string sourcePath = Path.Combine(_env.WebRootPath, "Images-left", c.CourseImageURL);
                string destinationPath = Path.Combine(_env.WebRootPath, "Images", c.CourseImageURL);

                if (System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.Move(sourcePath, destinationPath);
                }
                return Json(new { success = true, message= "Course Added Successfully.", redirectUrl = Url.Action("Index", "Home")});
            }
            catch (IOException)
            {
                return Json(new { success = false, message = "Error in adding the Course." });
            }
            
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(Student student)
        {
            string filePath = Path.Combine(_env.ContentRootPath, "Excel", "RegisteredStudents.xlsx");
            bool isMatch = false;

            if (System.IO.File.Exists(filePath))
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var workbook = new XLWorkbook(fs))
                {
                    var worksheet = workbook.Worksheet(1);
                    var usedRange = worksheet.RangeUsed();

                    if (usedRange != null)
                    {
                        var rows = usedRange.RowsUsed().Skip(1);
                        foreach (var row in rows)
                        {
                            // Use ?.Trim() to handle accidental whitespace in Excel cells
                            string nameFromExcel = row.Cell(1).GetValue<string>()?.Trim();
                            string passwordFromExcel = row.Cell(4).GetValue<string>()?.Trim();

                            if (nameFromExcel == student.StudentName && passwordFromExcel == student.StudentPassword)
                            {
                                isMatch = true;
                                break;
                            }
                        }
                    }
                }
            }

            if (isMatch)
            {
                HttpContext.Session.SetString("UserSession", student.StudentName);
                HttpContext.Session.SetString("UserName", student.StudentName);
                return Json(new { success = true, message = "Logged in successfully.", redirectUrl = Url.Action("Index", "Home") });
            }

            return Json(new { success = false, message = "Invalid credentials. Please try again." });
        }


        public IActionResult Logout()
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                HttpContext.Session.Remove("UserSession");
                return Json(new
                {
                    success = true,
                    message = "Logged out successfully.",
                    redirectUrl = Url.Action("Login", "Home") 
                });
            }
            return Json(new { success = true, message = "Logged out successfully.", redirectUrl = Url.Action("Login", "Home") });
        }


        public IActionResult Register()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Register(Student student)
        {

            if (!ModelState.IsValid)
                return View("Index");

            if (student.StudentPassword != student.StudentConfirmPassword)
            {
                return Json(new { success = false, message = "Password do not match" });
            }
            string folderPath = Path.Combine(_env.ContentRootPath, "Excel");
            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "RegisteredStudents.xlsx");

            using var workbook = System.IO.File.Exists(filePath)
                ? new XLWorkbook(filePath)
                : new XLWorkbook();

            var worksheet = workbook.Worksheets.FirstOrDefault()
                            ?? workbook.AddWorksheet("Submissions");


            if (worksheet.LastRowUsed() == null)
            {
                worksheet.Cell(1, 1).Value = "Student Name";
                worksheet.Cell(1, 2).Value = "Student Email";
                worksheet.Cell(1, 3).Value = "Student Phone";
                worksheet.Cell(1, 4).Value = "Student Password";
                worksheet.Cell(1, 5).Value = "Registration date";
            }

            int nextRow = (worksheet.LastRowUsed()?.RowNumber() ?? 1) + 1;

            worksheet.Cell(nextRow, 1).Value = student.StudentName;
            worksheet.Cell(nextRow, 2).Value = student.StudentEmail;
            worksheet.Cell(nextRow, 3).Value = student.StudentPhone;
            worksheet.Cell(nextRow, 4).Value = student.StudentPassword;
            worksheet.Cell(nextRow, 5).Value = DateTime.Now;


            workbook.SaveAs(filePath);
            HttpContext.Session.SetString("UserEmail", student.StudentEmail);
            return Json(new {success=true, message="Registered Successfully.", redirectUrl = Url.Action("Login", "Home")});
        }


        public IActionResult Forget()
        {
            return View(new Student());
        }


        [HttpPost]
        public IActionResult Forget(Student studentInput)
        {

            if (string.IsNullOrEmpty(studentInput.StudentName))
            {
                return Json(new {success = false, message= "Please provide a name." });
            }

            string filePath = Path.Combine(_env.ContentRootPath, "Excel", "RegisteredStudents.xlsx");

            if (System.IO.File.Exists(filePath))
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var workbook = new XLWorkbook(fs))
                {
                    var worksheet = workbook.Worksheet(1);
                    var rows = worksheet.RowsUsed().Skip(1);

                    foreach (var row in rows)
                    {
                        if (row.Cell(1).GetString().Equals(studentInput.StudentName, StringComparison.OrdinalIgnoreCase))
                        {
                            return Json(new { success = true, studentName = studentInput.StudentName });
                        }
                    }
                }
            }
            return Json(new { success = false, message = "User not found"});
        }


        [HttpPost]
        public IActionResult ChangePassword(string NewPassword, string studentName)
        {
            string filePath = Path.Combine(_env.ContentRootPath, "Excel", "RegisteredStudents.xlsx");
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
            using (var workbook = new XLWorkbook(fs))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RowsUsed().Skip(1);

                foreach (var row in rows)
                {
                    if (row.Cell(1).GetString() == studentName)
                    {
                        row.Cell(4).Value = NewPassword;
                        workbook.Save();
                        return Json(new { success = true, message = "Password changed successfully!", redirectUrl = Url.Action("Login", "Home") });
                    }
                }
            }
            return Json(new { success = false, message = "Username not found"});
        }


        [HttpPost]
        public IActionResult Feedback(int courseId, string courseName, string userFeedback)
        {
            string studentName = HttpContext.Session.GetString("UserName") ?? "Anonymous";

            try
            {
                string folderPath = Path.Combine(_env.ContentRootPath, "Excel");
                Directory.CreateDirectory(folderPath);
                string filePath = Path.Combine(folderPath, "Feedback.xlsx");

                using (var fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    using (var workbook = fs.Length > 0 ? new XLWorkbook(fs) : new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.FirstOrDefault() ?? workbook.AddWorksheet("Submissions");

                        if (worksheet.LastRowUsed() == null)
                        {
                            worksheet.Cell(1, 1).Value = "Student Name";
                            worksheet.Cell(1, 2).Value = "Course Id";
                            worksheet.Cell(1, 3).Value = "Course Name";
                            worksheet.Cell(1, 4).Value = "Feedback date";
                            worksheet.Cell(1, 5).Value = "Feedback";
                        }

                        int nextRow = (worksheet.LastRowUsed()?.RowNumber() ?? 1) + 1;
                        worksheet.Cell(nextRow, 1).Value = studentName;
                        worksheet.Cell(nextRow, 2).Value = courseId;
                        worksheet.Cell(nextRow, 3).Value = courseName;
                        worksheet.Cell(nextRow, 4).Value = DateTime.Now;
                        worksheet.Cell(nextRow, 5).Value = userFeedback;

                        workbook.SaveAs(fs);
                    }
                }
                return Json(new { success = true, message = "Success!" });
            }
            catch (IOException)
            {
                return Json(new { success = false, message = "Close the Feedback excel file first then try again." });
            }
        }


        public IActionResult Cart()
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                var cartJson = HttpContext.Session.GetString("Cart");
                var cartItems = string.IsNullOrEmpty(cartJson)
                                ? new List<CartItem>()
                                : JsonSerializer.Deserialize<List<CartItem>>(cartJson);

                return View(cartItems);
            }
            return RedirectToAction("Login");

        }


        [HttpPost]
        public IActionResult ToggleCart(int id, string actionType)
        {
            var course = GetCourses().FirstOrDefault(x => x.CourseId == id);
            if (course == null) return NotFound();

            var cartJson = HttpContext.Session.GetString("Cart");
            var cart = string.IsNullOrEmpty(cartJson)
                       ? new List<CartItem>()
                       : JsonSerializer.Deserialize<List<CartItem>>(cartJson);

            if (actionType.ToLower() == "add")
            {
                if (!cart.Any(x => x.Course.CourseId == id))
                {
                    cart.Add(new CartItem { Course = course, Quantity = 1 });
                }
            }
            else if (actionType.ToLower() == "remove")
            {
                var itemToRemove = cart.FirstOrDefault(x => x.Course.CourseId == id);
                if (itemToRemove != null) cart.Remove(itemToRemove);
            }

            if (cart.Count > 0)
                HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
            else
                HttpContext.Session.Remove("Cart");

            return PartialView("_CartButtonPartial", course);
        }



        [HttpPost]
        public IActionResult AjaxRemove(int id)
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (!string.IsNullOrEmpty(cartJson))
            {
                var cart = JsonSerializer.Deserialize<List<CartItem>>(cartJson);
                var itemToRemove = cart.FirstOrDefault(x => x.Course.CourseId == id);

                if (itemToRemove != null)
                {
                    cart.Remove(itemToRemove);

                    if (cart.Count > 0)
                    {
                        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
                    }

                    else
                    {
                        HttpContext.Session.Remove("Cart");
                    }

                    return Json(new { success = true, newCount = cart.Count });
                }
            }
            return Json(new { success = false, message = "Item not found" });
        }


        [HttpGet]
        public IActionResult GetCartCount()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            int count = 0;
            if (!string.IsNullOrEmpty(cartJson))
            {

                var items = JsonSerializer.Deserialize<List<CartItem>>(cartJson);
                count = items?.Count ?? 0;
            }
            return Json(new { count = count });
        }


        public IActionResult Profile()
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                string userName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login");

                string filePath = Path.Combine(_env.ContentRootPath, "Excel", "RegisteredStudents.xlsx");

                Student studentProfile = new Student();

                if (System.IO.File.Exists(filePath))
                {
                    using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var workbook = new XLWorkbook(fs))
                    {
                        var row = workbook.Worksheet(1).RowsUsed().Skip(1)
                                    .FirstOrDefault(r => r.Cell(1).GetValue<string>() == userName);

                        if (row != null)
                        {
                            studentProfile.StudentName = row.Cell(1).GetValue<string>();
                            studentProfile.StudentEmail = row.Cell(2).GetValue<string>();
                            studentProfile.StudentPhone = row.Cell(3).GetValue<string>();
                        }
                    }
                }

                return View(studentProfile);
            }
            return RedirectToAction("Login");
        }


        [HttpPost]
        public IActionResult UpdateProfile(Student model)
        {
            string userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login");

            string filePath = Path.Combine(_env.ContentRootPath, "Excel", "RegisteredStudents.xlsx");

            if (System.IO.File.Exists(filePath))
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
                using (var workbook = new XLWorkbook(fs))
                {
                    var worksheet = workbook.Worksheet(1);
                    var row = worksheet.RowsUsed().Skip(1)
                                .FirstOrDefault(r => r.Cell(1).GetValue<string>() == userName);

                    if (row != null)
                    {
                        row.Cell(2).Value = model.StudentEmail;
                        row.Cell(3).Value = model.StudentPhone;

                        workbook.Save();
                        TempData["ProfileUpdate"] = "Profile updated successfully!";
                    }
                }
            }

            return RedirectToAction("Profile");
        }




        [HttpPost]
        public IActionResult UpdatePassword(string currentPassword, string newPassword, string confirmPassword, string studentName)
        {
            var filePath = Path.Combine(_env.ContentRootPath, "Excel", "RegisteredStudents.xlsx");

            if (newPassword != confirmPassword)
            {
                TempData["PasswordUnmatched"] = "Confirm password do not match.";
                return RedirectToAction("Profile");
            }

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RowsUsed().Skip(1);
                bool found = false;

                foreach (var row in rows)
                {
                    if (row.Cell(1).GetString() == studentName && row.Cell(4).GetString() == currentPassword)
                    {
                        row.Cell(4).Value = newPassword;
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    workbook.Save();
                    TempData["PasswordUpdate"] = "Password changed successfully!";
                    return RedirectToAction("Profile");
                }
                else
                {
                    TempData["PasswordUnmatched"] = "Incorrect current password.";
                    return RedirectToAction("Profile");
                }
            }
        }

        private Student GetStudentFromExcel(string userName)
        {
            string filePath = Path.Combine(_env.ContentRootPath, "Excel", "RegisteredStudents.xlsx");
            Student student = new Student();

            if (System.IO.File.Exists(filePath))
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var workbook = new XLWorkbook(fs))
                {
                    var row = workbook.Worksheet(1).RowsUsed().Skip(1)
                                .FirstOrDefault(r => r.Cell(1).GetValue<string>() == userName);
                    if (row != null)
                    {
                        student.StudentName = row.Cell(1).GetValue<string>();
                        student.StudentEmail = row.Cell(2).GetValue<string>();
                        student.StudentPhone = row.Cell(3).GetValue<string>();
                    }
                }
            }
            return student;
        }


        public IActionResult StudentAnalysis(int id)
        {
            var model = new StudentAnalyticsViewModel
            {
                StudentId = id,
                StudentName = "John Doe",
                CompletionRate = 78.5,
                AverageGrade = 88.2,
                EngagementScore = 94,
                SubjectLabels = new List<string> { "Math", "Logic", "Coding", "Design", "Physics" },
                SubjectScores = new List<int> { 90, 70, 95, 60, 85 },
                Months = new List<string> { "Sep", "Oct", "Nov", "Dec", "Jan" },
                ProgressHistory = new List<double> { 45, 58, 62, 75, 88 }
            };

            return View(model);
        }

        public IActionResult ChallengingZone()
        {
            var viewModel = new StudentAnalyticsViewModel
            {
                StudentId = 101,
                StudentName = "Guest Learner",
                CompletionRate = 82.5,
                AverageGrade = 88.0,
                EngagementScore = 95,

                SubjectLabels = new List<string> { "Quizzes", "Logic Games", "Mathematics", "Aptitude" },
                SubjectScores = new List<int> { 92, 78, 85, 90 },

                Months = new List<string> { "Oct", "Nov", "Dec", "Jan" },
                ProgressHistory = new List<double> { 65, 72, 80, 88 }
            };

            return View(viewModel);
        }



        public IActionResult Manage()
        {
            return View();
        }

        public IActionResult DeleteCourse()
        {
            var course = new List<Course>();
            var courseList = GetCourses();
            foreach (var item in courseList)
            {
                course.Add(item);
            }
            return PartialView("_DeleteCourse", course);
        }

        
        public IActionResult EditCourse()
        {
            var course = new List<Course>();
            var courseList = GetCourses();
            foreach (var item in courseList)
            {
                course.Add(item);
            }
            return PartialView("_EditCourse", course);
        }



        [HttpPost]
        public IActionResult EditCourse(string courseName)
        {
            var folderPath2 = Path.Combine(_env.WebRootPath, "Images-left");
            var imageFiles = Directory.GetFiles(folderPath2)
                                      .Select(Path.GetFileName)
                                      .ToList();

            ViewBag.ImageList = new SelectList(imageFiles);

            var courseList = GetCourses();
            var course = courseList.FirstOrDefault(item => item.CourseName == courseName);

            if (course != null)
            {
                return PartialView("_EditCourseForm", course);
            }

            return BadRequest("Please select a valid course.");
        }


        [HttpPost]
        public IActionResult EditCourseForm(Course c)
        {
            try
            {
                string folderPath = Path.Combine(_env.ContentRootPath, "Excel");
                string filePath2 = Path.Combine(folderPath, "CourseData.xlsx");

                if (!System.IO.File.Exists(filePath2))
                {
                    return Json(new { success = false, message = "Excel file not found." });
                }

                using (var workbook = new XLWorkbook(filePath2))
                {
                    var worksheet = workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null) return Json(new { success = false, message = "Worksheet not found." });

                    var usedRange = worksheet.RangeUsed();
                    if (usedRange != null)
                    {
                        var rows = usedRange.RowsUsed().Skip(1);
                        foreach (var row in rows)
                        {
                            int courseIdInExcel = row.Cell(1).GetValue<int>();

                            if (courseIdInExcel == c.CourseId)
                            {
                                int currentRowNum = row.RowNumber();

                                worksheet.Cell(currentRowNum, 2).Value = c.CourseName;
                                worksheet.Cell(currentRowNum, 3).Value = c.CourseDescription;
                                worksheet.Cell(currentRowNum, 4).Value = "/Images/" + c.CourseImageURL;
                                worksheet.Cell(currentRowNum, 5).Value = c.CourseRating;
                                worksheet.Cell(currentRowNum, 6).Value = c.CourseDuration;
                                worksheet.Cell(currentRowNum, 7).Value = c.CourseDifficulty;
                                worksheet.Cell(currentRowNum, 8).Value = c.EnrolledStudentsCount;
                                worksheet.Cell(currentRowNum, 9).Value = c.CourseOverview;
                                worksheet.Cell(currentRowNum, 10).Value = c.YoutubeLink;
                                worksheet.Cell(currentRowNum, 11).Value = c.NotesLink;

                                workbook.Save(); 
                                return Json(new { success = true, message = "Course Edited Successfully.", redirectUrl = Url.Action("Index", "Home") });
                            }
                        }
                    }
                }
                return Json(new { success = false, message = "Course ID not found in Excel." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }




        [HttpPost]
        public IActionResult DeleteCourse(string courseName)
        {
            string filePath = Path.Combine(_env.ContentRootPath, "Excel", "CourseData.xlsx");

            if (System.IO.File.Exists(filePath))
            {
                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    var lastRow = worksheet.LastRowUsed().RowNumber();

                    for (int i = lastRow; i >= 2; i--)
                    {
                        var row = worksheet.Row(i);
                        if (row.Cell(2).GetValue<string>()?.Trim() == courseName)
                        {
                            row.Delete();
                            break;
                        }
                    }
                    workbook.Save();
                }
            }

            return Json(new { success = true, message = "Course deleted successfully"});
        }


    }

}



