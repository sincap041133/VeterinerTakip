using FluentValidation;
using VeterinerTakip.Api.Entities;

namespace VeterinerTakip.Api.Validators;

public class MuayeneKaydiValidator : AbstractValidator<MuayeneKaydi>
{
    private static readonly string[] GecerliDurumlar =
        ["Acik", "Beklemede", "Muayenede", "Tedavide", "Kapandi"];

    public MuayeneKaydiValidator()
    {
        RuleFor(x => x.HayvanAdi)
            .NotEmpty().WithMessage("Hayvan adı boş bırakılamaz.")
            .MaximumLength(100).WithMessage("Hayvan adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Tur)
            .NotEmpty().WithMessage("Tür alanı boş bırakılamaz.")
            .MaximumLength(50).WithMessage("Tür alanı en fazla 50 karakter olabilir.");

        RuleFor(x => x.Durum)
            .NotEmpty().WithMessage("Durum alanı boş bırakılamaz.")
            .Must(d => GecerliDurumlar.Contains(d))
            .WithMessage("Geçersiz durum değeri.");
    }
}