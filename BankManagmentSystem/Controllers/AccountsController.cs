using BankManagmentSystem.Helpers;
using BankManagmentSystem.Models;
using BankManagmentSystem.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankManagmentSystem.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly DataContext _dataContext;

        public AccountsController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // اعتبارسنجی اضافی
            if (string.IsNullOrWhiteSpace(request.AccountType))
            {
                return BadRequest(new { message = "نوع حساب الزامی است." });
            }

            Actions action = new Actions();

            var person = new Persons
            {
                PersonId = Guid.NewGuid(),
                Name = request.FirstName,
                LastName = request.LastName,
                Email = request.Email.Trim(),
                Password = action.CreatePassword()
            };

            var account = new Accounts
            {
                Id = Guid.NewGuid(),
                Budget = request.Budget,
                type = request.AccountType,          
                TransactionDate = DateTime.Now,
                PersonId = person.PersonId
            };

            _dataContext.Persons.Add(person);
            _dataContext.accounts.Add(account);

            await _dataContext.SaveChangesAsync();

            return Ok(new
            {
                accountId = account.Id,
                password = person.Password,
                message = "حساب با موفقیت ایجاد شد"
            });
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { message = "ایمیل و رمز عبور الزامی است." });

            var person = await _dataContext.Persons
                .FirstOrDefaultAsync(p =>
                    p.Email.Trim() == request.Email.Trim() &&
                    p.Password == request.Password);

            if (person == null)
                return Unauthorized(new { message = "ایمیل یا رمز عبور اشتباه است." });

            return Ok(new
            {
                message = "ورود با موفقیت انجام شد",
                personId = person.PersonId,
                fullName = $"{person.Name} {person.LastName}"
            });
        }
        [HttpGet("person/{personId}")]
        public async Task<IActionResult> GetByPerson(Guid personId)
        {
            var accounts = await _dataContext.accounts
                .Where(a => a.PersonId == personId)
                .ToListAsync();
            return Ok(accounts);
        }
        // POST /api/accounts/{id}/deposit
        [HttpPost("{id}/deposit")]
        public async Task<IActionResult> Deposit(Guid id, [FromBody] AmountRequest request)
        {
            try
            {
                var account = await _dataContext.accounts.FirstOrDefaultAsync(a => a.Id == id);
                if (account == null) return NotFound(new { message = "حساب یافت نشد." });
                if (request.Amount <= 0) return BadRequest(new { message = "مبلغ باید مثبت باشد." });

                account.Budget += request.Amount;
                account.TransactionDate = DateTime.Now;

                _dataContext.transactions.Add(new Transaction
                {
                    Id = Guid.NewGuid(),
                    AccountId = id,
                    type = "Deposit",
                    Amount = request.Amount,
                    Date = DateTime.Now,
                    BalanceAfter = account.Budget
                });

                await _dataContext.SaveChangesAsync();
                return Ok(new { message = "واریز موفق.", balance = account.Budget });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST /api/accounts/{id}/withdraw
        [HttpPost("{id}/withdraw")]
        public async Task<IActionResult> Withdraw(Guid id, [FromBody] AmountRequest request)
        {
            var account = await _dataContext.accounts.FirstOrDefaultAsync(a => a.Id == id);
            if (account == null) return NotFound(new { message = "حساب یافت نشد." });
            if (request.Amount <= 0) return BadRequest(new { message = "مبلغ باید مثبت باشد." });
            if (account.Budget < request.Amount) return BadRequest(new { message = "موجودی کافی نیست." });

            account.Budget -= request.Amount;
            account.TransactionDate = DateTime.Now;

            _dataContext.transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = id,
                type = "Withdrawal",
                Amount = request.Amount,
                Date = DateTime.Now,
                BalanceAfter = account.Budget
            });

            await _dataContext.SaveChangesAsync();
            return Ok(new { message = "برداشت موفق.", balance = account.Budget });
        }

        // POST /api/accounts/transfer
        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
        {
            var source = await _dataContext.accounts.FirstOrDefaultAsync(a => a.Id == request.SourceId);
            var dest = await _dataContext.accounts.FirstOrDefaultAsync(a => a.Id == request.DestinationId);

            if (source == null) return NotFound(new { message = "حساب مبدا یافت نشد." });
            if (dest == null) return NotFound(new { message = "حساب مقصد یافت نشد." });
            if (source.Budget < request.Amount) return BadRequest(new { message = "موجودی کافی نیست." });

            source.Budget -= request.Amount;
            dest.Budget += request.Amount;

            _dataContext.transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = request.SourceId,
                type = "Transfer",
                Amount = request.Amount,
                DestinationAccountId = request.DestinationId,
                Date = DateTime.Now,
                BalanceAfter = source.Budget
            });

            await _dataContext.SaveChangesAsync();
            return Ok(new { message = "انتقال موفق." });
        }

        // GET /api/accounts/{id}/transactions
        [HttpGet("{id}/transactions")]
        public async Task<IActionResult> GetTransactions(Guid id)
        {
            var transactions = await _dataContext.transactions
                .Where(t => t.AccountId == id)
                .OrderByDescending(t => t.Date)
                .ToListAsync();
            return Ok(transactions);
        }
    }
    public class AmountRequest
    {
        public int Amount { get; set; }
    }

    public class TransferRequest
    {
        public Guid SourceId { get; set; }
        public Guid DestinationId { get; set; }
        public int Amount { get; set; }
    }
}