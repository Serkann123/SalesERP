using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CustomerDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController
        : BaseCrudController<
            Customer,
            ResultCustomerDto,
            CreateCustomerDto,
            UpdateCustomerDto,
            GetCustomerDto>
    {
        private readonly ICustomerService _customerService;
        private readonly ICustomerDal _customerDal;

        public CustomerController(
            ICustomerService customerService,
            ICustomerDal customerDal,
            IMapper mapper)
            : base(customerService, mapper)
        {
            _customerService = customerService;
            _customerDal = customerDal;
        }

        protected override IQueryable<Customer> GetQuery()
        {
            return _customerService.TGetQueryable();
        }

        [Authorize(Policy = AppPermissions.Customer.Read)]
        public override Task<IActionResult> GetAll(
            [FromQuery] GridifyQuery query)
        {
            return base.GetAll(query);
        }

        [Authorize(Policy = AppPermissions.Customer.Read)]
        public override Task<IActionResult> GetById(int id)
        {
            return base.GetById(id);
        }

        [Authorize(Policy = AppPermissions.Customer.Create)]
        public override async Task<IActionResult> Create(
            CreateCustomerDto createDto)
        {
            var phoneExists =
                await _customerDal.ExistsByPhoneAsync(
                    createDto.Phone
                );

            if (phoneExists)
            {
                ModelState.AddModelError(
                    nameof(CreateCustomerDto.Phone),
                    "Bu telefon numarasý baþka bir müþteride kullanýlýyor."
                );

                return ValidationProblem(ModelState);
            }

            return await base.Create(createDto);
        }

        [Authorize(Policy = AppPermissions.Customer.Update)]
        public override async Task<IActionResult> Update(
            UpdateCustomerDto updateDto)
        {
            var phoneExists =
                await _customerDal.ExistsByPhoneAsync(
                    updateDto.Phone,
                    updateDto.CustomerId
                );

            if (phoneExists)
            {
                ModelState.AddModelError(
                    nameof(UpdateCustomerDto.Phone),
                    "Bu telefon numarasý baþka bir müþteride kullanýlýyor."
                );

                return ValidationProblem(ModelState);
            }

            return await base.Update(updateDto);
        }

        [Authorize(Policy = AppPermissions.Customer.Delete)]
        public override Task<IActionResult> Delete(int id)
        {
            return base.Delete(id);
        }
    }
}