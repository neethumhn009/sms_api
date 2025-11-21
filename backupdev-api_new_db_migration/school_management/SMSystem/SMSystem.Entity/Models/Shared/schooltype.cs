using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.Shared
{
   public enum schooltype
    {
        PublicSchool,
        PrivateSchool,
        CharterSchool,
        InternationalSchool,
        ReligiousSchool,
        MontessoriSchool,
        WaldorfSchool,
        VocationalorTechnicalSchool,
        SpecialEducationSchool,
        Other,
    }
    public enum lowestgradeoffered
    {
        PreKG,
LKG,
UKG,
Grade1 , 
Grade2 , 
Grade3  ,
Grade4  ,
Grade5  ,
Grade6  ,
Grade7  ,
Grade8  ,
Grade9  ,
Grade10  ,
Grade11  ,
Grade12  ,

    }
    public enum highestgradeoffered
    {
        PreKG,
        LKG,
        UKG,
        Grade1,
        Grade2,
        Grade3,
        Grade4,
        Grade5,
        Grade6,
        Grade7,
        Grade8,
        Grade9,
        Grade10,
        Grade11,
        Grade12,

    }
    public enum curriculum
    {
        NA,
        CBSE,
        ICSE,
        STATEBOARD,
        NIOS,
        InternationalCurriculum,
        InternationalBaccalaureate,
            Montessori,
            Waldorf,
            ReligiousCurriculum,
            SpecializedCurriculum,
            MixedorBlendedCurriculum,
            Other,

    }
    public enum firstlanguage
    {
        NA,
        Hindi,

        English,

       Bengali,

        Telugu,

        Marathi,

        Tamil,

        Urdu,

        Gujarati,

        Kannada,

        Odia,

        Malayalam,

        Punjabi,

        Assamese,

        Sanskrit,
    }
}
