using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace OneClickBusiness.Auto_Mapper
{
    public static class AutoMapperConfig
    {
        public static IMapper _mapper { get; set; }

        public static void Register()
        {
            var mapperConfig = new MapperConfiguration(
                config =>
                {
                    config.AddProfile<MyProfile>();
                }
            );

            _mapper = mapperConfig.CreateMapper();
        }

    }
}