using MusicStore.Common.Models;
using MusicStore.Infrastructure.Data;
using MusicStore.Infrastructure.Models;
using MusicStore.Infrastructure.Repositories;

namespace MusicStore.Infrastructure.Services;

public static class MusicStoreDbServiceFactory
{
    public static DbCrudServiceAsync<Instrument, InstrumentModel> CreateInstrumentService(
        MusicStoreContext context,
        IRepository<InstrumentModel> repository)
    {
        return new DbCrudServiceAsync<Instrument, InstrumentModel>(
            repository,
            context,
            toModel: ToInstrumentModel,
            toDomain: ToInstrumentDomain,
            applyUpdate: ApplyInstrumentUpdate);
    }

    public static DbCrudServiceAsync<Guitar, GuitarModel> CreateGuitarService(
        MusicStoreContext context,
        IRepository<GuitarModel> repository)
    {
        return new DbCrudServiceAsync<Guitar, GuitarModel>(
            repository,
            context,
            toModel: g => new GuitarModel
            {
                ExternalId = g.Id,
                Name = g.Name,
                Brand = g.Brand,
                Price = g.Price,
                ManufactureYear = g.ManufactureYear,
                StringsCount = g.StringsCount,
                BodyMaterial = g.BodyMaterial,
                IsElectric = g.IsElectric
            },
            toDomain: m => new Guitar
            {
                Id = m.ExternalId,
                Name = m.Name,
                Brand = m.Brand,
                Price = m.Price,
                ManufactureYear = m.ManufactureYear,
                StringsCount = m.StringsCount,
                BodyMaterial = m.BodyMaterial,
                IsElectric = m.IsElectric
            },
            applyUpdate: (m, g) =>
            {
                m.Name = g.Name;
                m.Brand = g.Brand;
                m.Price = g.Price;
                m.ManufactureYear = g.ManufactureYear;
                m.StringsCount = g.StringsCount;
                m.BodyMaterial = g.BodyMaterial;
                m.IsElectric = g.IsElectric;
            });
    }

    public static DbCrudServiceAsync<Synthesizer, SynthesizerModel> CreateSynthesizerService(
        MusicStoreContext context,
        IRepository<SynthesizerModel> repository)
    {
        return new DbCrudServiceAsync<Synthesizer, SynthesizerModel>(
            repository,
            context,
            toModel: s => new SynthesizerModel
            {
                ExternalId = s.Id,
                Name = s.Name,
                Brand = s.Brand,
                Price = s.Price,
                ManufactureYear = s.ManufactureYear,
                KeysCount = s.KeysCount,
                Polyphony = s.Polyphony,
                HasMidi = s.HasMidi
            },
            toDomain: m => new Synthesizer
            {
                Id = m.ExternalId,
                Name = m.Name,
                Brand = m.Brand,
                Price = m.Price,
                ManufactureYear = m.ManufactureYear,
                KeysCount = m.KeysCount,
                Polyphony = m.Polyphony,
                HasMidi = m.HasMidi
            },
            applyUpdate: (m, s) =>
            {
                m.Name = s.Name;
                m.Brand = s.Brand;
                m.Price = s.Price;
                m.ManufactureYear = s.ManufactureYear;
                m.KeysCount = s.KeysCount;
                m.Polyphony = s.Polyphony;
                m.HasMidi = s.HasMidi;
            });
    }

    public static DbCrudServiceAsync<Customer, CustomerModel> CreateCustomerService(
        MusicStoreContext context,
        IRepository<CustomerModel> repository)
    {
        return new DbCrudServiceAsync<Customer, CustomerModel>(
            repository,
            context,
            toModel: c => new CustomerModel
            {
                ExternalId = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                Phone = c.Phone,
                DiscountPercent = c.DiscountPercent
            },
            toDomain: m => new Customer
            {
                Id = m.ExternalId,
                FullName = m.FullName,
                Email = m.Email,
                Phone = m.Phone,
                DiscountPercent = m.DiscountPercent
            },
            applyUpdate: (m, c) =>
            {
                m.FullName = c.FullName;
                m.Email = c.Email;
                m.Phone = c.Phone;
                m.DiscountPercent = c.DiscountPercent;
            });
    }

    public static InstrumentModel ToInstrumentModel(Instrument domain)
    {
        return domain switch
        {
            Guitar g => new GuitarModel
            {
                ExternalId = g.Id,
                Name = g.Name,
                Brand = g.Brand,
                Price = g.Price,
                ManufactureYear = g.ManufactureYear,
                StringsCount = g.StringsCount,
                BodyMaterial = g.BodyMaterial,
                IsElectric = g.IsElectric
            },
            Synthesizer s => new SynthesizerModel
            {
                ExternalId = s.Id,
                Name = s.Name,
                Brand = s.Brand,
                Price = s.Price,
                ManufactureYear = s.ManufactureYear,
                KeysCount = s.KeysCount,
                Polyphony = s.Polyphony,
                HasMidi = s.HasMidi
            },
            _ => throw new NotSupportedException($"Непідтримуваний тип інструмента: {domain.GetType().Name}")
        };
    }

    public static Instrument ToInstrumentDomain(InstrumentModel model)
    {
        return model switch
        {
            GuitarModel g => new Guitar
            {
                Id = g.ExternalId,
                Name = g.Name,
                Brand = g.Brand,
                Price = g.Price,
                ManufactureYear = g.ManufactureYear,
                StringsCount = g.StringsCount,
                BodyMaterial = g.BodyMaterial,
                IsElectric = g.IsElectric
            },
            SynthesizerModel s => new Synthesizer
            {
                Id = s.ExternalId,
                Name = s.Name,
                Brand = s.Brand,
                Price = s.Price,
                ManufactureYear = s.ManufactureYear,
                KeysCount = s.KeysCount,
                Polyphony = s.Polyphony,
                HasMidi = s.HasMidi
            },
            _ => throw new NotSupportedException($"Непідтримувана модель БД: {model.GetType().Name}")
        };
    }

    private static void ApplyInstrumentUpdate(InstrumentModel model, Instrument domain)
    {
        model.Name = domain.Name;
        model.Brand = domain.Brand;
        model.Price = domain.Price;
        model.ManufactureYear = domain.ManufactureYear;

        if (model is GuitarModel gm && domain is Guitar g)
        {
            gm.StringsCount = g.StringsCount;
            gm.BodyMaterial = g.BodyMaterial;
            gm.IsElectric = g.IsElectric;
        }
        else if (model is SynthesizerModel sm && domain is Synthesizer s)
        {
            sm.KeysCount = s.KeysCount;
            sm.Polyphony = s.Polyphony;
            sm.HasMidi = s.HasMidi;
        }
    }
}
