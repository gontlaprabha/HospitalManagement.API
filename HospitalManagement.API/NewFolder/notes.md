private static List<Patient> patients = new List<Patient>
        {
            new Patient
            {
                PatientId = 1,
                Name = "Rahul",
                Age = 25,
                Gender = "Male",
                PhoneNumber = "9876543210"
            },

            new Patient
            {
                PatientId = 2,
                Name = "Priya",
                Age = 30,
                Gender = "Female",
                PhoneNumber = "9876543211"
            }
        };

        [HttpGet]
        public IActionResult GetPatients()
        {
            return Ok(patients);
        }

        [HttpPost]

        public IActionResult AddPatient(Patient patient)
        {
            patient.PatientId = patients.Count + 1;

            patients.Add(patient);

            return Ok(patient);


        }

        [HttpGet("{id}")]

        public IActionResult GetPatientById(int id)
        {
            var patient = patients.FirstOrDefault(p => p.PatientId == id);

            if( patient == null)
            {
                return NotFound("Patient Not Found");
            }

            return Ok(patient);
        }


        [HttpPut("{id}")]
        public IActionResult UpdatePatient(int id, Patient updatedPatient)
        {
            var patient = patients.FirstOrDefault(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            patient.Name = updatedPatient.Name;
            patient.Age = updatedPatient.Age;
            patient.Gender = updatedPatient.Gender;
            patient.PhoneNumber = updatedPatient.PhoneNumber;

            return Ok(patient);
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePatient(int id)
        {
            var patient = patients.FirstOrDefault(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound("Patient Not Found");
            }

            patients.Remove(patient);

            return Ok(patient);

        }



next stage-using async and await 

[ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public PatientsController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await _context.Patients.ToListAsync();

            return Ok(patients);
        }

        [HttpPost]
        public async Task<IActionResult> AddPatient(Patient patient)
        {
            _context.Patients.Add(patient);

            await _context.SaveChangesAsync();

            return Ok(patient);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetPatientByid(int id)
        {
            var patient = _context.Patients.FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound("Patient Not Found");
            }

            return Ok(patient);
        }

        

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, Patient updatedPatient)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            patient.Name = updatedPatient.Name;
            patient.Age = updatedPatient.Age;
            patient.Gender = updatedPatient.Gender;
            patient.PhoneNumber = updatedPatient.PhoneNumber;

            await _context.SaveChangesAsync();

            return Ok(patient);
        }


        [HttpDelete("{id}")]

        public async Task<IActionResult>DeletePatient(int id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound("Patient Not Found");
            }

            _context.Patients.Remove(patient);

            await _context.SaveChangesAsync();

            return Ok("Deleted Sucessfully");
        }




stage 3 with dto

namespace HospitalManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly HospitalDbContext _context;
        private readonly IPatientService _patientService;

        public PatientsController(HospitalDbContext context,IPatientService patientService)
        {
            _context = context;
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await _context.Patients.Select(p => new PatientResponseDto
            {
                PatientId = p.PatientId,
                Name = p.Name,
                Age = p.Age,
                Gender = p.Gender,
                PhoneNumber = p.PhoneNumber

            }).ToListAsync();

            return Ok(patients);
        }

        [HttpPost]
        public async Task<IActionResult> AddPatient(CreatePatientDto patientDto)
        {
            var patient = new Patient
            {
                Name = patientDto.Name,
                Age = patientDto.Age,
                Gender = patientDto.Gender,
                PhoneNumber=patientDto.PhoneNumber

            };

            _context.Patients.Add(patient);

            await _context.SaveChangesAsync();


            var response = new PatientResponseDto
            {
                PatientId = patient.PatientId,
                Name = patient.Name,
                Age = patient.Age,
                Gender = patient.Gender,
                PhoneNumber = patient.PhoneNumber
            };
            return CreatedAtAction(nameof(GetPatientById), new { id = patient.PatientId }, response);


        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _context.Patients
                .Where(p => p.PatientId == id)
                .Select(p => new PatientResponseDto
                {
                    PatientId = p.PatientId,
                    Name = p.Name,
                    Age = p.Age,
                    Gender = p.Gender,
                    PhoneNumber = p.PhoneNumber
                })
                .FirstOrDefaultAsync();

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, UpdatePatientDto updatedPatientDto)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            patient.Name = updatedPatientDto.Name;
            patient.Age = updatedPatientDto.Age;
            patient.Gender = updatedPatientDto.Gender;
            patient.PhoneNumber = updatedPatientDto.PhoneNumber;

            await _context.SaveChangesAsync();


            var response = new PatientResponseDto
            {
                PatientId = patient.PatientId,
                Name = patient.Name,
                Age = patient.Age,
                Gender = patient.Gender,
                PhoneNumber = patient.PhoneNumber
            };

            return Ok(response); 
        }


        [HttpDelete("{id}")]

        public async Task<IActionResult>DeletePatient(int id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound("Patient Not Found");
            }

            _context.Patients.Remove(patient);

            await _context.SaveChangesAsync();

            return Ok("Deleted Sucessfully");
        }

