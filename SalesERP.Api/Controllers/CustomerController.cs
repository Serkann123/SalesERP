using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CustomerDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomerController : BaseCrudController<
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

    protected override IQueryable<Customer>
        GetQuery()
    {
        return _customerService
            .TGetQueryable()
            .OrderBy(x => x.Name);
    }

    [Authorize(
        Policy = AppPermissions.Customer.Read)]
    public override Task<IActionResult> GetAll(
        [FromQuery] GridifyQuery query)
    {
        return base.GetAll(query);
    }

    [Authorize(
        Policy = AppPermissions.Customer.Read)]
    public override Task<IActionResult> GetById(
        int id)
    {
        return base.GetById(id);
    }

    [Authorize(
        Policy = AppPermissions.Customer.Create)]
    public override async Task<IActionResult> Create(
        CreateCustomerDto createDto)
    {
        var cancellationToken =
            HttpContext.RequestAborted;

        var normalizedPhone =
            NormalizePhone(createDto.Phone);

        var existingCustomer =
            await _customerDal
                .GetByPhoneIncludingInactiveAsync(
                    normalizedPhone,
                    cancellationToken:
                        cancellationToken);

        if (existingCustomer is not null)
        {
            if (existingCustomer.Status)
            {
                ModelState.AddModelError(
                    nameof(CreateCustomerDto.Phone),
                    "Bu telefon numarasý aktif bir müþteride zaten kullanýlýyor.");

                return ValidationProblem(ModelState);
            }

            // Ayný telefon numarasýna sahip pasif müþteri
            // yeniden aktif hâle getirilir.
            existingCustomer.Name =
                createDto.Name.Trim();

            existingCustomer.Phone =
                normalizedPhone;

            existingCustomer.Address =
                createDto.Address.Trim();

            existingCustomer.City =
                createDto.City.Trim();

            existingCustomer.District =
                createDto.District.Trim();

            existingCustomer.CustomerType =
                createDto.CustomerType;

            existingCustomer.Status = true;

            await _customerService.TUpdateAsync(
                existingCustomer);

            return Ok(
                "Pasif müþteri yeniden aktif hâle getirildi.");
        }

        createDto.Name =
            createDto.Name.Trim();

        createDto.Phone =
            normalizedPhone;

        createDto.Address =
            createDto.Address.Trim();

        createDto.City =
            createDto.City.Trim();

        createDto.District =
            createDto.District.Trim();

        return await base.Create(createDto);
    }

    [Authorize(
        Policy = AppPermissions.Customer.Update)]
    public override async Task<IActionResult> Update(
        UpdateCustomerDto updateDto)
    {
        var cancellationToken =
            HttpContext.RequestAborted;

        var customer =
            await _customerService.TGetByIdAsync(
                updateDto.CustomerId);

        if (customer is null)
        {
            return NotFound(
                "Güncellenecek müþteri bulunamadý.");
        }

        var normalizedPhone =
            NormalizePhone(updateDto.Phone);

        // Kendisini sorgunun dýþýnda býrak.
        var duplicateCustomer =
            await _customerDal
                .GetByPhoneIncludingInactiveAsync(
                    normalizedPhone,
                    updateDto.CustomerId,
                    cancellationToken);

        if (duplicateCustomer is not null)
        {
            ModelState.AddModelError(
                nameof(UpdateCustomerDto.Phone),
                duplicateCustomer.Status
                    ? "Bu telefon numarasý aktif bir müþteride zaten kullanýlýyor."
                    : "Bu telefon numarasý pasif bir müþteriye aittir. Pasif müþteriyi yeniden aktifleþtirmeniz gerekir.");

            return ValidationProblem(ModelState);
        }

        customer.Name =
            updateDto.Name.Trim();

        customer.Phone =
            normalizedPhone;

        customer.Address =
            updateDto.Address.Trim();

        customer.City =
            updateDto.City.Trim();

        customer.District =
            updateDto.District.Trim();

        customer.CustomerType =
            updateDto.CustomerType;

        if (updateDto.Status.HasValue)
        {
            customer.Status =
                updateDto.Status.Value;
        }

        await _customerService.TUpdateAsync(
            customer);

        return Ok(
            "Müþteri baþarýyla güncellendi.");
    }

    [Authorize(
        Policy = AppPermissions.Customer.Delete)]
    public override Task<IActionResult> Delete(
        int id)
    {
        return base.Delete(id);
    }

    private static string NormalizePhone(string phone)
    {
        return new string(
            phone.Where(char.IsDigit).ToArray());
    }
}