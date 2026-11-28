using FluentValidation;
using SPMSAPI.Dto.Auth;
using SPMSAPI.Dto.Priorities;
using SPMSAPI.Dto.ProjectAllocations;
using SPMSAPI.Dto.Projects;
using SPMSAPI.Dto.Roles;
using SPMSAPI.Dto.Statuses;
using SPMSAPI.Dto.Tasks;
using SPMSAPI.Dto.Users;

namespace SPMSAPI.Validators
{
    public class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        }
    }

    public class RegisterValidator : AbstractValidator<RegisterDto>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150);
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
            RuleFor(x => x.MobileNumber).NotEmpty().MaximumLength(15);
        }
    }

    public class CreateUserValidator : AbstractValidator<CreateUserDto>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150);
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
            RuleFor(x => x.MobileNumber).NotEmpty().MaximumLength(15);
            RuleFor(x => x.RoleId).GreaterThan(0);
        }
    }

    public class RoleValidator : AbstractValidator<ReqAddRoleDto>
    {
        public RoleValidator()
        {
            RuleFor(x => x.RoleName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Description).MaximumLength(250);
        }
    }

    public class UpdateRoleValidator : AbstractValidator<ReqUpdateRoleDto>
    {
        public UpdateRoleValidator()
        {
            RuleFor(x => x.RoleName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Description).MaximumLength(250);
        }
    }

    public class ProjectValidator : AbstractValidator<ReqProjectDto>
    {
        public ProjectValidator()
        {
            RuleFor(x => x.ProjectTitle).NotEmpty().MaximumLength(200);
            RuleFor(x => x.StudentId).GreaterThan(0);
            RuleFor(x => x.FacultyId).GreaterThan(0);
            RuleFor(x => x.ProjectStatus).GreaterThan(0);
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
        }
    }

    public class AllocationValidator : AbstractValidator<ReqProjectAllocationDto>
    {
        public AllocationValidator()
        {
            RuleFor(x => x.ProjectId).GreaterThan(0);
            RuleFor(x => x.StudentId).GreaterThan(0);
            RuleFor(x => x.FacultyId).GreaterThan(0);
        }
    }

    public class TaskValidator : AbstractValidator<ReqTaskDto>
    {
        public TaskValidator()
        {
            RuleFor(x => x.TaskTitle).NotEmpty().MaximumLength(200);
            RuleFor(x => x.AllocationId).GreaterThan(0);
            RuleFor(x => x.TaskStatus).GreaterThan(0);
            RuleFor(x => x.PriorityId).GreaterThan(0);
            RuleFor(x => x.AssignedScore).InclusiveBetween(0, 100);
            RuleFor(x => x.EarnedScore)
                .InclusiveBetween(0, 100)
                .LessThanOrEqualTo(x => x.AssignedScore)
                .When(x => x.EarnedScore.HasValue);
            RuleFor(x => x.ProgressPercentage).InclusiveBetween(0, 100);
            RuleFor(x => x.DueDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .When(x => x.StartDate.HasValue && x.DueDate.HasValue);
        }
    }

    public class StatusValidator : AbstractValidator<ReqStatusDto>
    {
        public StatusValidator()
        {
            RuleFor(x => x.StatusName).NotEmpty().MaximumLength(20);
            RuleFor(x => x.StatusCssClass).NotEmpty().MaximumLength(100);
        }
    }

    public class PriorityValidator : AbstractValidator<ReqPriorityDto>
    {
        public PriorityValidator()
        {
            RuleFor(x => x.PriorityName).NotEmpty().MaximumLength(20);
            RuleFor(x => x.PriorityCssClass).NotEmpty().MaximumLength(100);
        }
    }
}
