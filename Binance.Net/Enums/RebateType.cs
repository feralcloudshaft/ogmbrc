// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Binance.Net.Enums
{
    /// <summary>
    /// Type of rebate
    /// </summary>
    [JsonConverter(typeof(EnumConverter<RebateType>))]
    public enum RebateType
    {
        /// <summary>
        /// Commission rebate
        /// </summary>
        CommissionRebate = 1,
        /// <summary>
        /// Referral kickback
        /// </summary>
        ReferralKickback = 2
    }
}
