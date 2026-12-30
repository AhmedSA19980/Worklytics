using Admin.Core.interfaces.user;
using Microsoft.EntityFrameworkCore;
using Admin.Core.models;
using Admin.Core.DTOs.Login;
using Admin.Core.DTOs.users;
using System.Linq;


namespace Admin.Data
{

    public class UserRep : IUserRepository<User> 
    {
        private readonly AppDbContext _context;
   
        public UserRep(AppDbContext context)
        {
            _context = context;
        }


        public async Task<User> AddAsync(User enUser)
        {
            await _context.Users.AddAsync(enUser);
            await _context.SaveChangesAsync();
            return enUser;
        }


        public async Task<Tuple<string , string>> GetUsersWithDepartments()
        {
            var value = _context.Users.Include(d => d.Position.Department).Select(u => new { username = u.UserName, department = u.Position.Department.Name });

            return (Tuple<string , string>) value;
        }

        // users belong to department  A [s, , s  , , , s]
        // dictionary (<depname as key ,  hashset[] of users >)
        public async  Task<List< UsersBelongToDepartmentDTO>> GetUsersBelongToADepartmentByDepId(int departmentId)//review
        {
          return await  _context.Users.Include(dep => dep.Position.Department.Id == departmentId).Select(p => new UsersBelongToDepartmentDTO
          { 
          Id =  p.Id,
          HireDate = p.HireDate,
          DepName =   p.Position.Department.Name,
          Email = p.Email,
          EmpNo = p.EmployeeNumber,
          ManagerId =  p.ManagerId,
          Username = p.UserName,
          Roles = (List<string>)p.UserRoles.Select(r => r.Role.Name),
          PositionId = (int)p.PositionId,
          PosName = p.Position.Name,

          }).ToListAsync();

        }

        public IQueryable<string> GetUserDepartmentName(int userId)
        {
            var departmentname = _context.Users.Where(u => u.Id == userId)
               .Include(dep => dep.Position.Department).
               Select(upos => new { departmentName = upos.Position.Department.Name });

            return (IQueryable<string>)departmentname;

        }

        public  IQueryable< string> GetUserPosition(int userId)
        {
          var positioname =   _context.Users.Where(u => u.Id == userId)
                .Include(pos => pos.Position).
                Select(upos =>new { positionName =  upos.Position.Name });

            return (IQueryable<string>) positioname;
        }
        public async Task<bool> AssigningEmployeeNoToUser(int userId ,string empNo)
        {
           var user =  await _context.Users.FindAsync(userId);
            var emp = new User { EmployeeNumber = empNo };

            if (user != null)
            {
                _context.Users.Attach(emp);
                _context.Entry(emp).Property(p => p.EmployeeNumber).IsModified = true;
                return await _context.SaveChangesAsync() > 0;
            }

            throw new KeyNotFoundException("User is not found."); ; // user not found

        }

        public async Task<bool> AssigningPositionToEmployee(int userId, int positionId)
        {
            var user = await _context.Users.FindAsync(userId);
            var position = await _context.Positions.FindAsync(positionId);
            var emp = new User { PositionId = positionId };
            if (user != null && position != null)
            {
                _context.Users.Attach(emp);
                _context.Entry(emp).Property(p => p.PositionId).IsModified = true;
                return await _context.SaveChangesAsync() > 0;
            }
             throw new KeyNotFoundException("User or position is not found.");

        }

        public async Task<bool> AssigningManagertoEmpolyee(int userId , int managerId)
        {
            var user = await _context.Users.FindAsync(userId);
            var manager = await _context.Users.FindAsync(managerId);
            
            string managerKeyWord = "manager".ToLower();
            var validManager = manager.UserRoles.FirstOrDefault(r=>r.Role.Name.Contains(managerKeyWord));
            var emp = new User { ManagerId = managerId };

            if (user != null && (manager != null  &&  validManager != null) ) {
                _context.Users.Attach(emp);
                _context.Entry(emp).Property(p => p.ManagerId).IsModified = true;
                return await _context.SaveChangesAsync() > 0;
            }
            throw new KeyNotFoundException("User or manager is not found.");
        }
        public async Task<List<UsersBelongToDepartmentDTO>> GetUsersBelongToADepartmentByDepName(string depName)//review
        {
            return await _context.Users.Include(dep => dep.Position.Department.Name == depName).Select(p => new UsersBelongToDepartmentDTO
            {
                Id = p.Id,
                HireDate = p.HireDate,
                DepName = p.Position.Department.Name,
                Email = p.Email,
                EmpNo = p.EmployeeNumber,
                ManagerId = p.ManagerId,
                Username = p.UserName,
                Roles = (List<string>)p.UserRoles.Select(r => r.Role.Name),
                PositionId = (int)p.PositionId,
                PosName = p.Position.Name,

            }).ToListAsync();

        }


        public async Task<bool> ChangePasswordAsync(int userId ,   string password)
        {
            var user = new User { Id = userId, Password = password };

            _context.Users.Attach(user);
            _context.Entry(user).Property(u => u.Password).IsModified = true;
            bool res = await _context.SaveChangesAsync() > 0;
            return res;
        }

        public Task<User> FindUserByEmailAsync(string email)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public Task<User> FindUserByUsernameAsync(string userName)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);

        }

        public async Task<User> GetByIdAsync(int Id)
        {
            return await _context.Users.FindAsync(Id);
        }

        public async Task<List<User>> ListAllUserAsync()
        {
            List<User> users = await _context.Users.ToListAsync();
            return users;
        }

        public async Task<bool> UpdateAsync(User enUser)
        {

            _context.Users.Update(enUser);
            return await _context.SaveChangesAsync() > 0;
           

        }

        public async Task<List<Role>> GetUserRoles(int userId) {

            var userRole = await _context.UserRoles.Where(ur => ur.UserId == userId).Select(ur => ur.Role).ToListAsync();

            return userRole;

        }

      
        public async Task<List<string>> GetUserRolesById(int userId) {

            var user = await _context.UserRoles.Include(u => u.UserId == userId).Select(ur => ur.Role.Name).ToListAsync();

            return user;
        }

        public async Task<User> FindUserByUserNameAndPasswordAsync(LoginDto login) {

              return await _context.Users.FirstOrDefaultAsync(u => u.UserName == login.Login || u.Email == login.Login);

        }
        public async Task<bool> IsEmailTakenAsync(string Email) {

            return await _context.Users.FirstOrDefaultAsync(u => u.Email == Email ) != null;

        }

        public async Task<bool> IsUserNameTakenAsync(string Email)
        {

            return await _context.Users.FirstOrDefaultAsync(u => u.UserName == Email) != null;

        }
    }
}