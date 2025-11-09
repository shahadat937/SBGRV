using AutoMapper;
using SBGRV.Application.DTOS.BloodGroup;
using SBGRV.Application.DTOS.BusinessLine;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.DTOS.ComfirmLatitudeLongitude;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.DTOS.Division;
using SBGRV.Application.DTOS.Executive;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.DTOS.PartyBalance;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using SBGRV.Application.DTOS.PartyBalanceRecovery;
using SBGRV.Application.DTOS.RecoveryCollection;
using SBGRV.Application.DTOS.Thana;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            #region BloodGroup Mappings 
            CreateMap<BloodGroup, BloodGroupDto>().ReverseMap();
            CreateMap<BloodGroup, CreateBloodGroupDto>().ReverseMap();
            #endregion

            #region BusinessLine Mappings 
            CreateMap<BusinessLine, BusinessLineDto>().ReverseMap();
            CreateMap<BusinessLine, CreateBusinessLineDto>().ReverseMap();
            #endregion

            #region Party Mappings
            CreateMap<Party, PartyDto>()
                   .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.Name:null))
                   .ForMember(dest => dest.DivisionName, opt => opt.MapFrom(src => src.Division != null ? src.Division.Name:null))
                   .ForMember(dest => dest.ThanaName, opt => opt.MapFrom(src => src.Thana != null ? src.Thana.Name:null))
                   .ForMember(dest => dest.ExecutiveName, opt => opt.MapFrom(src => src.Executive != null ? src.Executive.ExecutiveName : null));
            CreateMap<Party, CreatePartyDto>().ReverseMap();
            CreateMap<Party, UpdatePartyDto>().ReverseMap();
            #endregion

            #region Executive Mappings
            CreateMap<Executive, ExecutiveDto>()
     .ForMember(dest => dest.Parties, opt => opt.MapFrom(src => src.Parties))
     .ReverseMap();
            CreateMap<Executive, CreateExecutiveDto>().ReverseMap();
            CreateMap<Executive, UpdateExecutiveDto>().ReverseMap();
            #endregion


            #region TourPlan Mappings
            // Map TourInfo to TourPlan DTOs
            CreateMap<TourInfo, PartyDto>()
    .ForMember(dest => dest.PartyId, opt => opt.MapFrom(src => src.PartyId ?? 0))
    .ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src.Party.PartyName))
    .ForMember(dest => dest.PartyAddress, opt => opt.MapFrom(src => src.Party.PartyAddress))
    .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.Party.DistrictId))
    .ForMember(dest => dest.DivisionId, opt => opt.MapFrom(src => src.Party.DivisionId))
    .ForMember(dest => dest.ThanaId, opt => opt.MapFrom(src => src.Party.ThanaId))
    .ForMember(dest => dest.ExecutiveId, opt => opt.MapFrom(src => src.Party.ExecutiveId))
    .ForMember(dest => dest.AreaName, opt => opt.MapFrom(src => src.Party.AreaName))
    .ForMember(dest => dest.ContactNo, opt => opt.MapFrom(src => src.Party.ContactNo))
    .ForMember(dest => dest.AlternativeContactNo, opt => opt.MapFrom(src => src.Party.AlternativeContactNo))
    .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.Party.EmailAddress))
    .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Party.IsActive))
    .ForMember(dest => dest.DivisionName, opt => opt.MapFrom(src => src.Party.Division.Name))
    .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.Party.District.Name))
    .ForMember(dest => dest.ThanaName, opt => opt.MapFrom(src => src.Party.Thana.Name))
    .ForMember(dest => dest.ExecutiveName, opt => opt.MapFrom(src => src.Party.Executive.ExecutiveName))
    .ForMember(dest => dest.TourDate, opt => opt.MapFrom(src => src.TourDate))
    .ForMember(dest => dest.TourStatus, opt => opt.MapFrom(src => src.TourStatus))
    .ForMember(dest => dest.TourDetails, opt => opt.MapFrom(src => src.TourDetails))
.ReverseMap();
            CreateMap<TourInfo, TourPlanDto>()
                //.ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src.Party != null ? src.Party.PartyName : null))
                .ReverseMap();
            //CreateMap<TourInfo, MyAssignedPartyDto>().ReverseMap();

            CreateMap<DataRow, MyAssignedPartyDto>()
                        .ForMember(dest => dest.DivisionId, opt => opt.MapFrom(src => src["DivisionId"]))
                        .ForMember(dest => dest.DivisionName, opt => opt.MapFrom(src => src["DivisionName"]))
                        .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src["DistrictId"]))
                        .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src["DistrictName"]))
                        .ForMember(dest => dest.AlternativeContactNo, opt => opt.MapFrom(src => src["AlternativeContactNo"]))
                        .ForMember(dest => dest.ThanaName, opt => opt.MapFrom(src => src["ThanaName"]))
                        .ForMember(dest => dest.ThanaId, opt => opt.MapFrom(src => src["ThanaId"]))
                        .ForMember(dest => dest.PartyId, opt => opt.MapFrom(src => src["PartyId"]))
                        .ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src["PartyName"]))
                        .ForMember(dest => dest.AreaName, opt => opt.MapFrom(src => src["AreaName"]))
                        .ForMember(dest => dest.ExecutiveId, opt => opt.MapFrom(src => src["ExecutiveId"]))
                        .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src["EmailAddress"]))
                        .ForMember(dest => dest.ContactNo, opt => opt.MapFrom(src => src["ContactNo"]))
                        .ForMember(dest => dest.TourDate, opt => opt.MapFrom(src => src["TourDate"] != DBNull.Value ? Convert.ToDateTime(src["TourDate"]) : (DateTime?)null))
                        .ForMember(dest => dest.TourDetails, opt => opt.MapFrom(src => src["TourDetails"]))
                        .ForMember(dest => dest.TourStatus, opt => opt.MapFrom(src => src["TourStatus"])).ReverseMap();

            CreateMap<TourInfo, CreateTourPlanDto>().ReverseMap();
            CreateMap<TourInfo, UpdateTourPlanDto>().ReverseMap();
            CreateMap<TourInfo, DeleteTourPlanDto>().ReverseMap();

            CreateMap<DataRow, PendingTourDateDto>()
                        .ForMember(dest => dest.TourDate, opt => opt.MapFrom(src => src["TourDate"]));

            #endregion

            #region Recovery Collection Mappings
            CreateMap<PartyBalanceRecovery, PartyBalanceRecoveryDto>().ReverseMap();
            CreateMap<PartyBalanceRecovery, CreatePartyBalanceRecoveryDto>().ReverseMap();
            CreateMap<PartyBalanceRecovery, UpdatePartyBalanceRecoveryDto>().ReverseMap();
            CreateMap<PartyBalanceRecovery, DeletePartyBalanceRecoveryDto>().ReverseMap();
            #endregion

            #region CollectionOutstandingBalance Mappings
            CreateMap<CollectionOutstandingBalance, CollectionOutstandingBalanceDto>()
          .ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src.Party != null ? src.Party.PartyName : null))
          .ForMember(dest => dest.ExecutiveName, opt => opt.MapFrom(src => src.Executive != null ? src.Executive.ExecutiveName : null))
          .ReverseMap();
            CreateMap<CollectionOutstandingBalance, CreateCollectionOutstandingBalanceDto>().ReverseMap();
            CreateMap<CollectionOutstandingBalance, UpdateCollectionOutstandingBalanceDto>().ReverseMap();
            CreateMap<CollectionOutstandingBalance, DeleteCollectionOutstandingBalanceDto>().ReverseMap();
            #endregion


            #region  Division mappings
            // ✅ Division <-> DivisionDto with Districts
            CreateMap<Division, DivisionDto>()
                .ForMember(dest => dest.Districts, opt => opt.MapFrom(src => src.Districts))
                .ReverseMap();
            CreateMap<Division, CreateDivisionDto>().ReverseMap();
            CreateMap<Division, UpdateDivisionDto>().ReverseMap();
            #endregion

            #region  District mappings
            CreateMap<District, DistrictDto>()
                .ForMember(dest => dest.DivisionName, opt => opt.MapFrom(
                    src => src.Division.Name));
            CreateMap<CreateDistrictDto, District>().ReverseMap();
            CreateMap<UpdateDistrictDto, District>().ReverseMap();
            #endregion

            #region  Thana mappings

            CreateMap<Thana, ThanaDto>()
    .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.Name : null))
    .ForMember(dest => dest.DivisionName, opt => opt.MapFrom(src => src.District != null && src.District.Division != null ? src.District.Division.Name : null));

            CreateMap<CreateThanaDto, Thana>().ReverseMap();
            CreateMap<UpdateThanaDto, Thana>().ReverseMap();
            #endregion

            #region  ComfirmLatitudeLongitude mappings
            CreateMap<ComfirmLatitudeLongitude, ComfirmLatitudeLongitudeDto>().ReverseMap();
            CreateMap<ComfirmLatitudeLongitude, CreateComfirmLatitudeLongitudeDto>().ReverseMap();
            CreateMap<ComfirmLatitudeLongitude, UpdateComfirmLatitudeLongitudeDto>().ReverseMap();
            #endregion

            #region  Party Balance Detail
            // Map domain entity to DTO
            CreateMap<PartyBalanceDetail, PartyBalanceDetailDto>().ReverseMap();

            // Map Create DTO to domain entity
            CreateMap<CreatePartyBalanceDetailDto, PartyBalanceDetail>().ReverseMap();

            // Map Update DTO to domain entity
            CreateMap<UpdatePartyBalanceDetailDto, PartyBalanceDetail>().ReverseMap();

            // Map Delete DTO to domain entity (if needed)
            CreateMap<DeletePartyBalanceDetailDto, PartyBalanceDetail>().ReverseMap();


            CreateMap<DataRow, PartyBalanceDetailsByUserDto>()
                            .ForMember(dest => dest.PartyBalanceId, opt => opt.MapFrom(src => Convert.ToInt32(src["PartyBalanceId"])))
                            .ForMember(dest => dest.PartyBalanceDetailId, opt => opt.MapFrom(src => Convert.ToInt32(src["PartyBalanceDetailId"])))
                            .ForMember(dest => dest.CollectionId, opt => opt.MapFrom(src => src["CollectionId"] == DBNull.Value ? (int?)null : Convert.ToInt32(src["CollectionId"])))
                            .ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src["PartyName"].ToString()))
                            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src["Location"].ToString()))
                            .ForMember(dest => dest.BusinesslineName, opt => opt.MapFrom(src => src["BusinesslineName"].ToString()))
                            .ForMember(dest => dest.OutstandingBalance, opt => opt.MapFrom(src => Convert.ToDecimal(src["OutstandingBalance"])))
                            .ForMember(dest => dest.BalanceAsOfDate, opt => opt.MapFrom(src => Convert.ToDateTime(src["BalanceAsOfDate"])))
                            .ForMember(dest => dest.CollectionAmount, opt => opt.MapFrom(src => src["CollectionAmount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(src["CollectionAmount"])))
                            .ForMember(dest => dest.CollectionDate, opt => opt.MapFrom(src => src["CollectionDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(src["CollectionDate"])))
                            .ForMember(dest => dest.CollectionStatus, opt => opt.MapFrom(src => src["CollectionStatus"].ToString()));

            #endregion

            #region  Party Balance
            // Domain -> DTO
            CreateMap<DataRow, CollectionByUserDto>()
            .ForMember(dest => dest.PartyBalanceId, opt => opt.MapFrom(src => Convert.ToInt32(src["PartyBalanceId"])))
            .ForMember(dest => dest.PartyBalanceDetailId, opt => opt.MapFrom(src => Convert.ToInt32(src["PartyBalanceDetailId"])))
            .ForMember(dest => dest.CollectionId, opt => opt.MapFrom(src =>
                src["CollectionId"] == DBNull.Value ? (int?)null : Convert.ToInt32(src["CollectionId"])))
            .ForMember(dest => dest.PartyId, opt => opt.MapFrom(src => Convert.ToInt32(src["PartyId"])))
            .ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src["PartyName"].ToString()))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src["Location"].ToString()))
            .ForMember(dest => dest.BusinessLineId, opt => opt.MapFrom(src =>
                src["BusinesslineId"] == DBNull.Value ? 0 : Convert.ToInt32(src["BusinesslineId"])))
            .ForMember(dest => dest.BusinessLineName, opt => opt.MapFrom(src => src["BusinesslineName"].ToString()))
            .ForMember(dest => dest.OutstandingBalance, opt => opt.MapFrom(src =>
                src["OutstandingBalance"] == DBNull.Value ? 0 : Convert.ToDecimal(src["OutstandingBalance"])))
            .ForMember(dest => dest.Balance, opt => opt.MapFrom(src =>
                src["Balance"] == DBNull.Value ? 0 : Convert.ToDecimal(src["Balance"])))
            .ForMember(dest => dest.BalanceAsOfDate, opt => opt.MapFrom(src =>
                src["BalanceAsOfDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(src["BalanceAsOfDate"])))
            .ForMember(dest => dest.CollectionAmount, opt => opt.MapFrom(src =>
                src["CollectionAmount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(src["CollectionAmount"])))
            .ForMember(dest => dest.CollectionDate, opt => opt.MapFrom(src =>
                src["CollectionDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(src["CollectionDate"])))
            .ForMember(dest => dest.TourDate, opt => opt.MapFrom(src =>
                src["TourDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(src["TourDate"])))
            .ForMember(dest => dest.CollectionStatus, opt => opt.MapFrom(src => src["CollectionStatus"].ToString()));



            CreateMap<Party, PartyDto>()
                  .ForMember(dest => dest.ExecutiveName, opt => opt.MapFrom(src => src.Executive != null ? src.Executive.ExecutiveName : null))
                  .ForMember(dest => dest.DivisionName, opt => opt.MapFrom(src => src.District != null ? src.Division.Name : null))
                  .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.Name : null))
                  .ForMember(dest => dest.ThanaName, opt => opt.MapFrom(src => src.Thana != null ? src.Thana.Name : null));
            // DTO -> Domain
            CreateMap<CreatePartyBalanceDto, PartyBalance>().ReverseMap();
            CreateMap<UpdatePartyBalanceDto, PartyBalance>().ReverseMap();
            CreateMap<DeletePartyBalanceDto, PartyBalance>().ReverseMap();
            CreateMap<PartyBalance, PartyBalanceDto>().ReverseMap();
            #endregion

            CreateMap<DataRow, PartyBalanceRecoveryByUserDto>()
    .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => Guid.Parse(src["CreatedBy"].ToString())))
    .ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src["PartyName"].ToString()))
    .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => Convert.ToDateTime(src["DateCreated"])))
    .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src =>
        src["Latitude"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(src["Latitude"])))
    .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src =>
        src["Longitude"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(src["Longitude"])))
    .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => src["Remarks"].ToString()));
        }
    }
}
