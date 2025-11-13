using BookApp.DTO_s;
using FluentValidation;

namespace BookApp.Validators
{
    public class BookInserValidation:AbstractValidator<BookDTO>
    {
        public BookInserValidation()
        {
            RuleFor(x=>x.BaBook_Name).NotEmpty();
        }
    }

    public class BookVerValidator:AbstractValidator<BookDTO>
    {
        public BookVerValidator()
        {
            RuleFor(x => x.BaBook_visible)
                .Equal(1)
                .WithMessage("El libro debe estar visible (BaBook_visible = 1).");

        }
    }
}
