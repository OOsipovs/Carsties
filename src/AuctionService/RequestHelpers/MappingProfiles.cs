using System;
using AuctionService.Entities;
using AutoMapper;
using AuctionService.DTOs;

namespace AuctionService.RequestHelpers;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Auction, AuctionDTO>().IncludeMembers(s => s.Item);
        CreateMap<Item, AuctionDTO>();
        CreateMap<CreateAuctionDTO, Auction>().ForMember(dest => dest.Item, opt => opt.MapFrom(s => s));
        CreateMap<CreateAuctionDTO, Item>();
    }
}
