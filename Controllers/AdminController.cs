using votersurvey.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.IO;

namespace votersurvey.Controllers
{
    public class AdminController : Controller
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();
        Random Random = new Random();
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }

        #region Admin Login

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Username, string Password)
        {
            tbl_AdminLogin obj = db.tbl_AdminLogin
                                   .Where(x => x.UserName == Username &&
                                               x.Password == Password)
                                   .SingleOrDefault();

            if (obj != null)
            {
                Session["adminid"] = obj.Id;
                Session["adminUser"] = obj.UserName;
                Session.Timeout = 10;

                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.mode = "Invalid Email Id Or Password";
                return View();
            }
        }

        #endregion

        #region State

        public ActionResult AddState()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddState(tbl_State model)
        {
            if (model != null && !string.IsNullOrWhiteSpace(model.StateName))
            {
                string stateName = model.StateName.Trim();

                // Check duplicate (case-insensitive)
                var isExists = db.tbl_State
                    .Any(x => x.StateName.ToLower() == stateName.ToLower());

                if (isExists)
                {
                    TempData["SuccessMessage"] = "This State already exists!";
                    return RedirectToAction("AddState");
                }

                model.StateName = stateName;

                db.tbl_State.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "State Added Successfully";
            }

            return RedirectToAction("AddState");
        }

        public ActionResult StateList()
        {
            var State = db.tbl_State.ToList();
            return View(State);
        }
        public ActionResult EditState(int id)
        {
            var Surveyer = db.tbl_State.Find(id);
            return View(Surveyer);
        }

        [HttpPost]
        public ActionResult UpdateState(tbl_State model)
        {
            var data = db.tbl_State.Find(model.Id);

            if (data != null)
            {
                data.StateName = model.StateName;

                db.SaveChanges();

                TempData["SuccessMessage"] = "State Updated Successfully";
            }

            return RedirectToAction("EditState", new { id = model.Id });
        }

        public ActionResult DeleteState(int id)
        {
            var data = db.tbl_State.Find(id);

            if (data != null)
            {


                db.tbl_State.Remove(data);
                db.SaveChanges();

                TempData["DeleteMessage"] = "State Deleted Successfully";
            }

            return RedirectToAction("StateList");
        }
        #endregion State

        #region District

        public ActionResult AddDistrict()
        {
            ViewBag.State = db.tbl_State.ToList();
            return View();
        }
        [HttpPost]
        public ActionResult AddDistrict(tbl_District model)
        {
            if (model != null && !string.IsNullOrWhiteSpace(model.DistrictName) && model.SID > 0)
            {
                string districtName = model.DistrictName.Trim();

                // ✅ Correct duplicate check: State + District
                var isExists = db.tbl_District.Any(x =>
                    x.SID == model.SID &&
                    x.DistrictName.ToLower() == districtName.ToLower()
                );

                if (isExists)
                {
                    TempData["SuccessMessage"] = "This District already exists for selected State!";
                    return RedirectToAction("AddDistrict");
                }

                model.DistrictName = districtName;

                db.tbl_District.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "District Added Successfully";
            }
            else
            {
                TempData["SuccessMessage"] = "Please select State and enter District Name!";
            }

            return RedirectToAction("AddDistrict");
        }
        public ActionResult DistrictList()
        {
            var district = (from d in db.tbl_District
                            join s in db.tbl_State
                            on d.SID equals s.Id
                            select new DistrictVM
                            {
                                Id = d.Id,
                                DistrictName = d.DistrictName,
                                StateName = s.StateName
                            }).ToList();

            return View(district);
        }
        public ActionResult EditDistrict(int id)
        {
            var Surveyer = db.tbl_District.Find(id);
            ViewBag.State = db.tbl_State.ToList();

            return View(Surveyer);
        }



        [HttpPost]
        public ActionResult UpdateDistrict(tbl_District model)
        {
            var data = db.tbl_District.Find(model.Id);

            if (data != null)
            {
                data.SID = model.SID;
                data.DistrictName = model.DistrictName;

                db.SaveChanges();

                TempData["SuccessMessage"] = "District Updated Successfully";
            }

            return RedirectToAction("EditDistrict", new { id = model.Id });
        }

        public ActionResult DeleteDistrict(int id)
        {
            var data = db.tbl_District.Find(id);

            if (data != null)
            {


                db.tbl_District.Remove(data);
                db.SaveChanges();

                TempData["DeleteMessage"] = "District Deleted Successfully";
            }

            return RedirectToAction("DistrictList");
        }

        #endregion District

        #region Assembly
        public ActionResult AddAssembly()
        {
            ViewBag.State = db.tbl_State.ToList();

            ViewBag.District = new List<tbl_District>();
            var assemblyList =
                (from a in db.tbl_Assembly

                 join s in db.tbl_State
                 on a.StateId equals s.Id

                 join d in db.tbl_District
                 on a.DistrictId equals d.Id
                 select new AssemblyVM
                 {
                     Id = a.Id,
                     AssemblyName = a.AssemblyName,
                     StateName = s.StateName,
                     DistrictName = d.DistrictName

                 }).ToList();
            return View(assemblyList);
        }

        [HttpPost]
        public ActionResult AddAssembly(tbl_Assembly model)
        {
            if (model != null &&
                model.StateId > 0 &&
                model.DistrictId > 0 &&
                !string.IsNullOrWhiteSpace(model.AssemblyName))
            {
                string assemblyName = model.AssemblyName.Trim();

                // ✅ Duplicate check: State + District + Assembly
                var isExists = db.tbl_Assembly.Any(x =>
                    x.StateId == model.StateId &&
                    x.DistrictId == model.DistrictId &&
                    x.AssemblyName.ToLower() == assemblyName.ToLower()
                );

                if (isExists)
                {
                    TempData["ErrorMessage"] = "This Assembly already exists for selected State and District!";
                    return RedirectToAction("AddAssembly");
                }

                model.AssemblyName = assemblyName;

                db.tbl_Assembly.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Assembly Added Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Please fill all required fields!";
            }

            return RedirectToAction("AddAssembly");
        }

        public ActionResult EditAssembly(int id)
        {
            ViewBag.State = db.tbl_State.ToList();

            var assembly = db.tbl_Assembly.Find(id);

            ViewBag.District = db.tbl_District.Where(x => x.SID == assembly.StateId).ToList();

            return View(assembly);
        }



        [HttpPost]
        public ActionResult UpdateAssembly(tbl_Assembly model)
        {
            var data = db.tbl_Assembly.Find(model.Id);

            if (data != null)
            {
                data.StateId = model.StateId;
                data.DistrictId = model.DistrictId;
                data.AssemblyName = model.AssemblyName;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Assembly Updated Successfully";
            }

            return RedirectToAction("EditAssembly", new { id = model.Id });
        }

        public ActionResult DeleteAssembly(int id)
        {
            var data = db.tbl_Assembly.Find(id);

            if (data != null)
            {


                db.tbl_Assembly.Remove(data);
                db.SaveChanges();

                TempData["DeleteMessage"] = "Assembly Deleted Successfully";
            }

            return RedirectToAction("AddAssembly");
        }

        #endregion Assembly

        #region Block 
        public JsonResult GetDistrictByState(int stateId)
        {
            var districtList = db.tbl_District
                                 .Where(x => x.SID == stateId)
                                 .Select(x => new
                                 {
                                     x.Id,
                                     x.DistrictName
                                 }).ToList();

            return Json(districtList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAssemblyByDistrict(int districtId)
        {
            var assemblyList = db.tbl_Assembly
                                 .Where(x => x.DistrictId == districtId)
                                 .Select(x => new
                                 {
                                     x.Id,
                                     x.AssemblyName
                                 }).ToList();

            return Json(assemblyList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBlockByAssembly(int assemblyId)
        {
            var blockList = db.tbl_Block
                              .Where(x => x.AssemblyId == assemblyId)
                              .Select(x => new
                              {
                                  x.Id,
                                  x.BlockName
                              }).ToList();

            return Json(blockList, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPanchayatByBlock(int BlockId)
        {
            var panchayat = db.tbl_Panchayat
                              .Where(x => x.BlockId == BlockId)
                              .Select(x => new
                              {
                                  x.Id,
                                  x.PanchayatName
                              }).ToList();

            return Json(panchayat, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddBlock()
        {
            ViewBag.State = db.tbl_State.ToList();

            ViewBag.District = new List<tbl_District>();

            ViewBag.Assembly = new List<tbl_Assembly>();

            var blockList =
                (from b in db.tbl_Block

                 join s in db.tbl_State
                 on b.StateId equals s.Id

                 join d in db.tbl_District
                 on b.DistrictId equals d.Id

                 join a in db.tbl_Assembly
                 on b.AssemblyId equals a.Id

                 select new BlockVM
                 {
                     Id = b.Id,
                     BlockName = b.BlockName,
                     StateName = s.StateName,
                     DistrictName = d.DistrictName,
                     AssemblyName = a.AssemblyName
                 }).ToList();

            return View(blockList);
        }
        [HttpPost]
        public ActionResult AddBlock(tbl_Block model)
        {
            if (model != null &&
                model.StateId > 0 &&
                model.DistrictId > 0 &&
                model.AssemblyId > 0 &&
                !string.IsNullOrWhiteSpace(model.BlockName))
            {
                string blockName = model.BlockName.Trim();

                // ✅ Duplicate check: State + District + Assembly + Block
                var isExists = db.tbl_Block.Any(x =>
                    x.StateId == model.StateId &&
                    x.DistrictId == model.DistrictId &&
                    x.AssemblyId == model.AssemblyId &&
                    x.BlockName.ToLower() == blockName.ToLower()
                );

                if (isExists)
                {
                    TempData["ErrorMessage"] = "This Block already exists for selected State, District and Assembly!";
                    return RedirectToAction("AddBlock");
                }

                model.BlockName = blockName;

                db.tbl_Block.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Block Added Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Please fill all required fields!";
            }

            return RedirectToAction("AddBlock");
        }
        public ActionResult EditBlock(int id)
        {
            ViewBag.State = db.tbl_State.ToList();

            var block = db.tbl_Block.Find(id);

            ViewBag.District = db.tbl_District.Where(x => x.SID == block.StateId).ToList();

            ViewBag.Assembly = db.tbl_Assembly.Where(x => x.DistrictId == block.DistrictId).ToList();

            return View(block);
        }

        [HttpPost]
        public ActionResult UpdateBlock(tbl_Block model)
        {
            var data = db.tbl_Block.Find(model.Id);

            if (data != null)
            {
                data.StateId = model.StateId;
                data.DistrictId = model.DistrictId;
                data.AssemblyId = model.AssemblyId;
                data.BlockName = model.BlockName;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Block Updated Successfully";
            }

            return RedirectToAction("EditBlock", new { id = model.Id });
        }

        public ActionResult DeleteBlock(int id)
        {
            var data = db.tbl_Block.Find(id);

            if (data != null)
            {
                db.tbl_Block.Remove(data);
                db.SaveChanges();

                TempData["DeleteMessage"] = "Block Deleted Successfully";
            }

            return RedirectToAction("AddBlock");
        }
        #endregion Block

        #region Paanchayat

        public ActionResult AddPanchayat()
        {
            ViewBag.State = db.tbl_State.ToList();

            ViewBag.District = new List<tbl_District>();

            ViewBag.Assembly = new List<tbl_Assembly>();

            ViewBag.Block = new List<tbl_Block>();

            return View();
        }

        [HttpPost]
        public ActionResult AddPanchayat(tbl_Panchayat model)
        {
            if (model != null &&
                model.StateId > 0 &&
                model.DistrictId > 0 &&
                model.AssemblyId > 0 &&
                model.BlockId > 0 &&
                !string.IsNullOrWhiteSpace(model.PanchayatName))
            {
                string name = model.PanchayatName.Trim();

                // ✅ DUPLICATE CHECK (ALL LEVELS)
                var isExists = db.tbl_Panchayat.Any(x =>
                    x.StateId == model.StateId &&
                    x.DistrictId == model.DistrictId &&
                    x.AssemblyId == model.AssemblyId &&
                    x.BlockId == model.BlockId &&
                    x.PanchayatName.ToLower() == name.ToLower()
                );

                if (isExists)
                {
                    TempData["ErrorMessage"] = "This Panchayat already exists for selected State / District / Assembly / Block!";
                    return RedirectToAction("AddPanchayat");
                }

                model.PanchayatName = name;

                db.tbl_Panchayat.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Panchayat Added Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Please fill all required fields!";
            }

            return RedirectToAction("AddPanchayat");
        }

        public ActionResult PanchayatList()
        {
            var panchayatList =
                (from p in db.tbl_Panchayat

                 join s in db.tbl_State
                 on p.StateId equals s.Id

                 join d in db.tbl_District
                 on p.DistrictId equals d.Id

                 join a in db.tbl_Assembly
                 on p.AssemblyId equals a.Id

                 join b in db.tbl_Block
                 on p.BlockId equals b.Id

                 select new PanchayatVM
                 {
                     Id = p.Id,

                     PanchayatName = p.PanchayatName,

                     StateName = s.StateName,

                     DistrictName = d.DistrictName,

                     AssemblyName = a.AssemblyName,

                     BlockName = b.BlockName
                 }).ToList();

            return View(panchayatList);
        }



        public ActionResult EditPanchayat(int id)
        {
            ViewBag.State = db.tbl_State.ToList();

            var panchayat = db.tbl_Panchayat.Find(id);

            ViewBag.District = db.tbl_District.Where(x => x.SID == panchayat.StateId).ToList();

            ViewBag.Assembly = db.tbl_Assembly.Where(x => x.DistrictId == panchayat.DistrictId).ToList();

            ViewBag.Block = db.tbl_Block.Where(x => x.AssemblyId == panchayat.AssemblyId).ToList();

            return View(panchayat);
        }


        [HttpPost]
        public ActionResult UpdatePanchayat(tbl_Panchayat model)
        {
            var data = db.tbl_Panchayat.Find(model.Id);

            if (data != null)
            {
                data.PanchayatName = model.PanchayatName;
                data.StateId = model.StateId;
                data.DistrictId = model.DistrictId;
                data.AssemblyId = model.AssemblyId;
                data.BlockId = model.BlockId;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Panchayat Updated Successfully";
            }

            return RedirectToAction("EditPanchayat", new { id = model.Id });
        }

        public ActionResult DeletePanchayat(int id)
        {
            var data = db.tbl_Panchayat.Find(id);

            if (data != null)
            {
                db.tbl_Panchayat.Remove(data);
                db.SaveChanges();

                TempData["DeleteMessage"] = "Panchayat Deleted Successfully";
            }

            return RedirectToAction("PanchayatList");
        }


        #endregion Panchayat

        #region Booth

        public ActionResult AddBooth()
        {
            ViewBag.State = db.tbl_State.ToList();

            ViewBag.District = new List<tbl_District>();

            ViewBag.Assembly = new List<tbl_Assembly>();

            ViewBag.Block = new List<tbl_Block>();

            ViewBag.Panchayat = new List<tbl_Panchayat>();

            return View();
        }

        [HttpPost]
        public ActionResult AddBooth(tbl_Booth model)
        {
            try
            {
                // Model Validation
                if (!ModelState.IsValid)
                {
                    string errors = string.Join(", ",
                        ModelState.Values
                                  .SelectMany(v => v.Errors)
                                  .Select(e => e.ErrorMessage));

                    TempData["ErrorMessage"] = errors;

                    ViewBag.State = db.tbl_State.ToList();
                    ViewBag.District = new List<tbl_District>();
                    ViewBag.Assembly = new List<tbl_Assembly>();
                    ViewBag.Block = new List<tbl_Block>();
                    ViewBag.Panchayat = new List<tbl_Panchayat>();

                    return View(model);
                }

                // Required Validation
                if (model.StateId == null ||
                    model.DistrictId == null ||
                    model.AssemblyId == null ||
                    model.BlockId == null ||
                    model.PanchayatId == null)
                {
                    TempData["ErrorMessage"] =
                        "Please select State, District, Assembly, Block and Panchayat.";

                    return RedirectToAction("AddBooth");
                }

                // Booth Name Validation
                if (string.IsNullOrWhiteSpace(model.BoothName))
                {
                    TempData["ErrorMessage"] = "Booth Name is required.";
                    return RedirectToAction("AddBooth");
                }

                // Duplicate Check
                bool isExist = db.tbl_Booth.Any(x =>
                    x.StateId == model.StateId &&
                    x.DistrictId == model.DistrictId &&
                    x.AssemblyId == model.AssemblyId &&
                    x.BlockId == model.BlockId &&
                    x.PanchayatId == model.PanchayatId &&
                    x.BoothName == model.BoothName
                );

                if (isExist)
                {
                    TempData["ErrorMessage"] =
                        "This Booth already exists.";

                    return RedirectToAction("AddBooth");
                }

                // Save Record
                db.tbl_Booth.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] =
                    "Booth Added Successfully";

                return RedirectToAction("AddBooth");
            }
            catch (Exception ex)
            {
                string error = ex.Message;

                if (ex.InnerException != null)
                {
                    error += " | " + ex.InnerException.Message;
                }

                TempData["ErrorMessage"] = error;

                return RedirectToAction("AddBooth");
            }
        }



        public ActionResult BoothList()
        {
            var boothList =
                (from bo in db.tbl_Booth

                 join s in db.tbl_State
                 on bo.StateId equals s.Id

                 join d in db.tbl_District
                 on bo.DistrictId equals d.Id

                 join a in db.tbl_Assembly
                 on bo.AssemblyId equals a.Id

                 join b in db.tbl_Block
                 on bo.BlockId equals b.Id

                 join p in db.tbl_Panchayat
                 on bo.PanchayatId equals p.Id

                 select new BoothVM
                 {
                     Id = bo.Id,
                     BoothName = bo.BoothName,
                     StateName = s.StateName,
                     DistrictName = d.DistrictName,
                     AssemblyName = a.AssemblyName,
                     BlockName = b.BlockName,
                     PanchayatName = p.PanchayatName
                 }).ToList();

            return View(boothList);
        }

        public ActionResult EditBooth(int id)
        {
            ViewBag.State = db.tbl_State.ToList();

            var booth = db.tbl_Booth.Find(id);

            ViewBag.District = db.tbl_District.Where(x => x.SID == booth.StateId).ToList();

            ViewBag.Assembly = db.tbl_Assembly.Where(x => x.DistrictId == booth.DistrictId).ToList();

            ViewBag.Block = db.tbl_Block.Where(x => x.AssemblyId == booth.AssemblyId).ToList();

            ViewBag.Panchayat = db.tbl_Panchayat.Where(x => x.BlockId == booth.BlockId).ToList();

            return View(booth);
        }

        [HttpPost]
        public ActionResult UpdateBooth(tbl_Booth model)
        {
            var data = db.tbl_Booth.Find(model.Id);

            if (data != null)
            {
                data.BoothName = model.BoothName;

                data.StateId = model.StateId;
                data.DistrictId = model.DistrictId;
                data.AssemblyId = model.AssemblyId;
                data.BlockId = model.BlockId;
                data.PanchayatId = model.PanchayatId;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Booth Updated Successfully";

            }

            return RedirectToAction("EditBooth", new { id = model.Id });
        }

        public ActionResult TotalSurveyList(string type = "")
        {
            var surveyList = db.tbl_BoothSurvey.AsQueryable();

            if (type == "today")
            {
                DateTime istToday = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "India Standard Time").Date;
                surveyList = surveyList.Where(x => DbFunctions.TruncateTime(x.CreateDate) == istToday);
            }

            surveyList = surveyList.OrderByDescending(x => x.Id);

            return View(surveyList.ToList());
        }

        [HttpPost]
        public JsonResult DeleteSurvey(int id)
        {
            var survey = db.tbl_BoothSurvey.FirstOrDefault(x => x.Id == id);

            if (survey != null)
            {
                db.tbl_BoothSurvey.Remove(survey);
                db.SaveChanges();

                return Json(new { success = true });
            }

            return Json(new { success = false });
        }
        public ActionResult PrintAllBoothSurveys()
        {
            var data = db.tbl_BoothSurvey
                         .OrderByDescending(x => x.Id)
                         .ToList();

            return View(data);
        }


        public ActionResult DeleteBooth(int id)
        {
            var data = db.tbl_Booth.Find(id);

            if (data != null)
            {
                db.tbl_Booth.Remove(data);
                db.SaveChanges();

                TempData["DeleteMessage"] = "Booth Deleted Successfully";
            }

            return RedirectToAction("BoothList");
        }


        #endregion Booth

        #region Add_Survey
        public ActionResult AddSurveyer()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SurveyForm(SurveyForm model, HttpPostedFileBase UserImage, HttpPostedFileBase AdharImageFile, HttpPostedFileBase PanImageFile, HttpPostedFileBase VoterIdImageFile, HttpPostedFileBase DrivingLicenseImageFile)
        {
            var existingMobile = db.SurveyForms
                       .FirstOrDefault(x => x.MobileNumber == model.MobileNumber);

            if (existingMobile != null)
            {
                TempData["ErrorMessage"] = "Mobile Number already registered.";
                return RedirectToAction("AddSurveyer");
            }
            // User Image Upload
            if (UserImage != null)
            {
                string userImage = FileUploader.UploadImage(UserImage, "Images");

                if (userImage == "file_too_large")
                {
                    TempData["ErrorMessage"] = "User Image size is too large.";
                    return RedirectToAction("AddSurveyer");
                }

                if (userImage == "not_allowed")
                {
                    TempData["ErrorMessage"] = "User Image format not allowed.";
                    return RedirectToAction("AddSurveyer");
                }

                model.UserImage = userImage;
            }

            // Aadhaar Image
            if (AdharImageFile != null)
            {
                string adharImage = FileUploader.UploadImage(AdharImageFile, "Images");

                if (adharImage != "file_too_large" && adharImage != "not_allowed")
                {
                    model.AdharImage = adharImage;
                }
            }

            // PAN Image
            if (PanImageFile != null)
            {
                string panImage = FileUploader.UploadImage(PanImageFile, "Images");

                if (panImage != "file_too_large" && panImage != "not_allowed")
                {
                    model.PanImage = panImage;
                }
            }

            // Voter ID Image
            if (VoterIdImageFile != null)
            {
                string voterImage = FileUploader.UploadImage(VoterIdImageFile, "Images");

                if (voterImage != "file_too_large" && voterImage != "not_allowed")
                {
                    model.VoterIdImage = voterImage;
                }
            }

            // Driving License Image
            if (DrivingLicenseImageFile != null)
            {
                string licenseImage = FileUploader.UploadImage(DrivingLicenseImageFile, "Images");

                if (licenseImage != "file_too_large" && licenseImage != "not_allowed")
                {
                    model.DrivingLicenseImage = licenseImage;
                }
            }
            var count = db.SurveyForms.Count() + 1;

            model.UniqueId = "VSW" + count.ToString("D3");
            model.CreatedDate = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "India Standard Time");

            db.SurveyForms.Add(model);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Data Added Successfully";

            return RedirectToAction("AddSurveyer");
        }


        public ActionResult EmployeeAssignedVillageList(int id)
        {
            var employee = db.SurveyForms.FirstOrDefault(x => x.Id == id);

            if (employee == null)
            {
                return HttpNotFound();
            }

            // Assigned village ids split
            var villageIds = (employee?.AssignedVillageId ?? "")
    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(x => Convert.ToInt32(x.Trim()))
    .ToList();

            var surveyData = (from p in db.tbl_Panchayat
                              join b in db.tbl_Block
                              on p.BlockId equals b.Id into blockData
                              from b in blockData.DefaultIfEmpty()

                              where villageIds.Contains(p.Id)

                              select new EmployeeAssignedVillageVM
                              {
                                  EmployeeId = employee.Id,
                                  EmployeeName = employee.FullName,
                                  VillageId = p.Id,
                                  VillageName = p.PanchayatName,
                                  BlockId = b != null ? b.Id : (int?)null,
                                  BlockName = b != null ? b.BlockName : ""
                              }).ToList();

            return View(surveyData);
        }


        public ActionResult EmployeeVillageSurveyList(int employeeId, int villageId, bool today = false)
        {
            var query = db.Tbl_Survey_ManageMent.Where(x => x.SurveyEmployeeId == employeeId && x.VillageId == villageId);

            if (today)
            {
                var indiaTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "India Standard Time").Date;

                query = query.Where(x => x.CreateDate.HasValue && x.CreateDate.Value.Year == indiaTime.Year && x.CreateDate.Value.Month == indiaTime.Month && x.CreateDate.Value.Day == indiaTime.Day);
            }

            var surveyList = query
                            .Select(x => new EmployeeSurveyListVM
                            {
                                Id = x.Id,
                                Name = x.VoterName,
                                MobileNo = x.MobileNo,
                                VoterId = x.VoterId,
                                Gender = x.Gender,
                                Age = x.Age
                            })
                            .ToList();

            return View(surveyList);
        }

        public ActionResult SurveyerList()
        {

            var data = db.SurveyForms.ToList();
            ViewBag.Village = db.tbl_Panchayat.ToList();
            ViewBag.Data = data;
            return View(data);
        }
        public ActionResult EditSurveyer(int id)
        {
            var Surveyer = db.SurveyForms.Find(id);
            return View(Surveyer);
        }

        [HttpPost]
        public ActionResult UpdateSurveyer(
       SurveyForm model,
       HttpPostedFileBase UserImageFile,
       HttpPostedFileBase AdharImageFile,
       HttpPostedFileBase PanImageFile,
       HttpPostedFileBase VoterIdImageFile,
       HttpPostedFileBase DrivingLicenseImageFile,
       string OldImage,
       string OldAdharImage,
       string OldPanImage,
       string OldVoterIdImage,
       string OldDrivingLicenseImage)
        {
            var data = db.SurveyForms.Find(model.Id);

            if (data != null)
            {
                data.FullName = model.FullName;
                data.FatherName = model.FatherName;
                data.MobileNumber = model.MobileNumber;
                data.AlternateNumber = model.AlternateNumber;
                data.Email = model.Email;
                data.Address = model.Address;
                data.State = model.State;
                data.District = model.District;
                data.AadhaarNumber = model.AadhaarNumber;
                data.VoterID = model.VoterID;
                data.JoiningDate = model.JoiningDate;
                data.Password = model.Password;

                // User Image
                if (UserImageFile != null)
                {
                    string image = FileUploader.UploadImage(UserImageFile, "Images");

                    if (image != "file_too_large" && image != "not_allowed")
                    {
                        data.UserImage = image;
                    }
                }
                else
                {
                    data.UserImage = OldImage;
                }

                // Aadhaar Image
                if (AdharImageFile != null)
                {
                    string image = FileUploader.UploadImage(AdharImageFile, "Images");

                    if (image != "file_too_large" && image != "not_allowed")
                    {
                        data.AdharImage = image;
                    }
                }
                else
                {
                    data.AdharImage = OldAdharImage;
                }

                // PAN Image
                if (PanImageFile != null)
                {
                    string image = FileUploader.UploadImage(PanImageFile, "Images");

                    if (image != "file_too_large" && image != "not_allowed")
                    {
                        data.PanImage = image;
                    }
                }
                else
                {
                    data.PanImage = OldPanImage;
                }

                // Voter ID Image
                if (VoterIdImageFile != null)
                {
                    string image = FileUploader.UploadImage(VoterIdImageFile, "Images");

                    if (image != "file_too_large" && image != "not_allowed")
                    {
                        data.VoterIdImage = image;
                    }
                }
                else
                {
                    data.VoterIdImage = OldVoterIdImage;
                }

                // Driving License Image
                if (DrivingLicenseImageFile != null)
                {
                    string image = FileUploader.UploadImage(DrivingLicenseImageFile, "Images");

                    if (image != "file_too_large" && image != "not_allowed")
                    {
                        data.DrivingLicenseImage = image;
                    }
                }
                else
                {
                    data.DrivingLicenseImage = OldDrivingLicenseImage;
                }

                db.SaveChanges();

                TempData["SuccessMessage"] = "Data Updated Successfully";
            }

            return RedirectToAction("EditSurveyer", new { id = model.Id });
        }
        public ActionResult DeleteSurveyer(int id)
        {
            var data = db.SurveyForms.Find(id);

            if (data != null)
            {
                if (!string.IsNullOrEmpty(data.UserImage))
                {
                    string imagePath = Server.MapPath(data.UserImage);

                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                db.SurveyForms.Remove(data);
                db.SaveChanges();

                TempData["DeleteMessage"] = "Data Deleted Successfully";
            }

            return RedirectToAction("SurveyerList");
        }
        public ActionResult ViewSurveyer(int id)
        {
            var Surveyer = db.SurveyForms.Find(id);
            return View(Surveyer);
        }

        #endregion Add_Survey


        #region AssignedVillage
        public JsonResult GetAssignedVillage(int surveyerId)
        {
            var data = db.SurveyForms.Where(x => x.Id == surveyerId).Select(x => x.AssignedVillageId).FirstOrDefault();

            List<int> villageIds = new List<int>();

            if (!string.IsNullOrEmpty(data))
            {
                villageIds = data.Split(',').Select(int.Parse).ToList();
            }

            return Json(villageIds, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveAssignedVillage(int surveyerId, List<int> villageIds)
        {
            var surveyer = db.SurveyForms.FirstOrDefault(x => x.Id == surveyerId);

            if (surveyer != null)
            {
                surveyer.AssignedVillageId = string.Join(",", villageIds);

                db.SaveChanges();

                return Json("Village Assigned Successfully");
            }

            return Json("Surveyer Not Found");
        }
        #endregion

        #region Booth Servey List Api ke through
        public ActionResult BoothServeyList()
        {
            var data = db.tbl_BoothSurvey
                         .OrderByDescending(x => x.Id)
                         .ToList();

            return View(data);
        }

        public ActionResult BoothSurveyDetails(int id)
        {
            var data = db.tbl_BoothSurvey.FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                return HttpNotFound();
            }

            var employeeName = db.SurveyForms
                                 .Where(x => x.Id == data.SurveyEmployeeId)
                                 .Select(x => x.FullName)
                                 .FirstOrDefault();

            ViewBag.EmployeeName = employeeName;

            return View(data);
        }
        #endregion
    }

}