using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SBGRV.Shared.Constant.Constants;

namespace SBGRV.Application
{
    public static class SBGRVRoutePrefix
    {
        private const string SVGRVRoutePrefixBase = ApiRoutePrefix.RoutePrefixBase + "sbgrv/";

        public const string authentication = SVGRVRoutePrefixBase + "authentication";

        public const string BloodGroup = SVGRVRoutePrefixBase + "blood-group";

        public const string BusinessLine = SVGRVRoutePrefixBase + "business-line";

        public const string Party = SVGRVRoutePrefixBase + "party";

        public const string Executive = SVGRVRoutePrefixBase + "executive";

        public const string TourPlan = SVGRVRoutePrefixBase + "tour-plan";

        public const string PartyBalanceRecovery = SVGRVRoutePrefixBase + "party-balance-recovery";

        public const string CollectionOutstandingBalance = SVGRVRoutePrefixBase + "collection-outstanding-balance";

        public const string Division = SVGRVRoutePrefixBase + "division";

        public const string District = SVGRVRoutePrefixBase + "district";

        public const string Thana = SVGRVRoutePrefixBase + "thana";

        public const string ComfirmLatitudeLongitude = SVGRVRoutePrefixBase + "comfirm-latitude-longitude";

        public const string PartyBalanceDetail = SVGRVRoutePrefixBase + "party-balance-detail";

        public const string PartyBalance = SVGRVRoutePrefixBase + "party-balance";

        public const string AspNetUsers = SVGRVRoutePrefixBase + "AspNet-Users";
    }
}
