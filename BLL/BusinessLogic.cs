using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;
using DLL;

namespace BLL
{
    public class BusinessLogic
    {
        public static DateTime GetServerDate()
        {
          return Convert.ToDateTime(DBHelper.ExecuteScalar(CommandType.Text, "Select top 1 cast(DayOpenDate as Date) from ClubTimesheet where DayCloseDate is null order by Id desc", null));
        }
        public static DataTable Authenticate(string username, string password)
        {
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter { ParameterName = "@vUserName", Value = username });
                Parameters.Add(new SqlParameter { ParameterName = "@vPassword", Value = password });
                return DBHelper.ExecuteDataTable("[dbo].[prcUserAuthentication]", Parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
       
        public static void Logout(string objectId)
        {
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter { ParameterName = "@ObjectId", Value = objectId });
                DBHelper.ExecuteNonQuery(CommandType.Text, "Update [dbo].[AdminLoginLog] Set LoggedOutAt = [dbo].[GetDateT]() where ObjectId = @ObjectId",Parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static object LastLoggedInId()
        {
            try
            {
                return DBHelper.ExecuteScalar(CommandType.Text, "Select top 1 ObjectId from [dbo].[AdminLoginLog] where LoggedOutAt is NULL order by Id desc");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable AuthenticateWebAdmin(string username, string password)
        {
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter { ParameterName = "@vUserName", Value = username });
                Parameters.Add(new SqlParameter { ParameterName = "@vPassword", Value = password });
                return DBHelper.ExecuteDataTable("[dbo].[prcUserAuthenticationWebAdmin]", Parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataTable AuthenticateAdmin(string username, string password)
        {
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter { ParameterName = "@vUserName", Value = username });
                Parameters.Add(new SqlParameter { ParameterName = "@vPassword", Value = password });
                return DBHelper.ExecuteDataTable("[dbo].[prcUserAuthenticationAdmin]", Parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable DashboardCounters()
        {
            try
            {
                return DBHelper.ExecuteDataTable("[dbo].[prcDashboardCounters]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int ManageLocation(string name, string nameLocal, int displayOrder, bool isActive, int id, string receiptHeaderLogo)
        {
            int rows = 0;
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();

                Parameters.Add(new SqlParameter { ParameterName = "@ID", Value = id });
                Parameters.Add(new SqlParameter { ParameterName = "@Name", Value = name });
                Parameters.Add(new SqlParameter { ParameterName = "@NameLocal", Value = nameLocal });
                Parameters.Add(new SqlParameter { ParameterName = "@DisplayOrder", Value = displayOrder });
                Parameters.Add(new SqlParameter { ParameterName = "@IsActive", Value = isActive });
                Parameters.Add(new SqlParameter { ParameterName = "@ReceiptHeaderLogo", Value = (object)receiptHeaderLogo ?? DBNull.Value});

                rows = Convert.ToInt32(DBHelper.ExecuteScalar(CommandType.StoredProcedure, "[dbo].[InsertUpdateMstLocation]", Parameters));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return rows;
        }
        public static int ManageResource(int? id, int locationId, string name, string nameLocal,
            decimal? minBillAmount, bool? bookingAllowed,
            decimal? maxCreditLimit, int? displayOrder, bool isActive, decimal? minBookingAmount,
            string availableImageUrl, string notAvailableImageUrl)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@ID", (object)id ?? DBNull.Value),
                new SqlParameter("@LocationID", locationId),
                new SqlParameter("@Name", (object)name ?? DBNull.Value),
                new SqlParameter("@NameLocal", (object)nameLocal ?? DBNull.Value),
                new SqlParameter("@MinBillAmount", (object)minBillAmount ?? DBNull.Value),
                new SqlParameter("@BookingAllowed", (object)bookingAllowed ?? DBNull.Value),
                new SqlParameter("@MaxCreditLimit", (object)maxCreditLimit ?? DBNull.Value),
                new SqlParameter("@DisplayOrder", (object)displayOrder ?? DBNull.Value),
                new SqlParameter("@IsActive", isActive),
                new SqlParameter("@MinBookingAmount", (object)minBookingAmount ?? DBNull.Value),
                new SqlParameter("@AvailableForBookingTableImageUrl", (object)availableImageUrl ?? DBNull.Value),
                new SqlParameter("@NotAvailableForBookingTableImageUrl", (object)notAvailableImageUrl ?? DBNull.Value)
            };

            return Convert.ToInt32( DBHelper.ExecuteScalar(CommandType.StoredProcedure, "[dbo].[InsertUpdateMstResource]", parameters));
        }

        public static int ManageResourceName(int? id, int locationId, int resouceId, string name, string nameLocal, string imageUrl, int? minimumPerson,
            int? seatingCapacity, decimal? minBillAmount, bool? bookingAllowed, decimal? minBookingAmount,
            decimal? maxCreditLimit, int? displayOrder, bool isActive)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@ID", (object)id ?? DBNull.Value),
                new SqlParameter("@LocationID", locationId),
                new SqlParameter("@ResourceID", resouceId),
                new SqlParameter("@Name", (object)name ?? DBNull.Value),
                new SqlParameter("@NameLocal", (object)nameLocal ?? DBNull.Value),
                new SqlParameter("@ImageUrl", (object)imageUrl ?? DBNull.Value), //
                new SqlParameter("@MinimumPerson", (object)minimumPerson ?? DBNull.Value),
                new SqlParameter("@SeatingCapacity", (object)seatingCapacity ?? DBNull.Value),
                new SqlParameter("@MinBillAmount", (object)minBillAmount ?? DBNull.Value),
                new SqlParameter("@BookingAllowed", bookingAllowed),
                new SqlParameter("@MinBookingAmount", (object)minBookingAmount ?? DBNull.Value),
                new SqlParameter("@MaxCreditLimit", (object)maxCreditLimit ?? DBNull.Value),
                new SqlParameter("@DisplayOrder", (object)displayOrder ?? DBNull.Value),
                new SqlParameter("@IsActive", isActive)
            };

            object result = DBHelper.ExecuteScalar(
                CommandType.StoredProcedure,
                "[dbo].[InsertUpdateMstResourceName]",
                parameters
            );

            if (result != null && result != DBNull.Value)
            {
                int resultId; // ✅ renamed
                if (int.TryParse(result.ToString(), out resultId))
                    return resultId;
            }

            return 0;

            //return Convert.ToInt32(DBHelper.ExecuteScalar(CommandType.StoredProcedure, "[dbo].[InsertUpdateMstResourceName]", parameters));
        }

        public static int ManageMasterCategory(
    string name,
    string nameLocal,
    bool isActive,
    string imageUrl,
    int? displayOrder,
    bool imageToBeUpdated,
    int id)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                SqlParameter returnSP = new SqlParameter
                {
                    Direction = ParameterDirection.ReturnValue
                };

                parameters.Add(new SqlParameter("@ID", id));
                parameters.Add(new SqlParameter("@Name", (object)name ?? DBNull.Value));
                parameters.Add(new SqlParameter("@NameLocal", (object)nameLocal ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsActive", isActive));
                parameters.Add(new SqlParameter("@ImageUrl", (object)imageUrl ?? DBNull.Value));
                parameters.Add(new SqlParameter("@DisplayOrder", (object)displayOrder ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ImageToBeUpdated", false));

                parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "[dbo].[ManageMstMasterCategory]",
                    parameters
                );

                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int ManageCategory(
    int? masterCategoryId,
    string name,
    string nameLocal,
    string colorCode,
    bool isActive,
    int displayOrder,
    string imageUrl,
    bool imageToBeUpdated,
    int id)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                SqlParameter returnSP = new SqlParameter
                {
                    Direction = ParameterDirection.ReturnValue
                };

                parameters.Add(new SqlParameter("@ID", id));
                parameters.Add(new SqlParameter("@MasterCategoryID", (object)masterCategoryId ?? DBNull.Value));
                parameters.Add(new SqlParameter("@Name", (object)name ?? DBNull.Value));
                parameters.Add(new SqlParameter("@NameLocal", (object)nameLocal ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ColorCode", (object)colorCode ?? DBNull.Value));
                parameters.Add(new SqlParameter("@DisplayOrder", displayOrder));
                parameters.Add(new SqlParameter("@IsActive", isActive));
                parameters.Add(new SqlParameter("@ImageUrl", (object)imageUrl ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ImageToBeUpdated", imageToBeUpdated));

                parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "[dbo].[ManageMstCategory]",
                    parameters
                );

                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int ManageMenuItem(
    int id,
    int masterCategoryId,
    int categoryId,
    string name,
    string nameLocal,
    string displayNameOnVoucher,
    bool? isCombo,
    string imageUrl,
    int displayOrder,
    bool isActive,

    bool? isAccessibleToSpecificRole,
    bool? isQuantityEditable,
    bool? isCommissionApplicable,
    bool? isSingleQuantityItem,
    int? singleQuantityValue,
    bool? isUserImageAllowed,
    string features,

    bool imageToBeUpdated)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                SqlParameter returnSP = new SqlParameter
                {
                    Direction = ParameterDirection.ReturnValue
                };

                parameters.Add(new SqlParameter("@ID", id));
                parameters.Add(new SqlParameter("@MasterCategoryID", masterCategoryId));
                parameters.Add(new SqlParameter("@CategoryID", categoryId));
                parameters.Add(new SqlParameter("@Name", (object)name ?? DBNull.Value));
                parameters.Add(new SqlParameter("@NameLocal", (object)nameLocal ?? DBNull.Value));
                parameters.Add(new SqlParameter("@DisplayNameOnVoucher", (object)displayNameOnVoucher ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsCombo", (object)isCombo ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ImageUrl", (object)imageUrl ?? DBNull.Value));
                parameters.Add(new SqlParameter("@DisplayOrder", displayOrder));
                parameters.Add(new SqlParameter("@IsActive", isActive));

                parameters.Add(new SqlParameter("@IsAccessibleToSpecificRole", (object)isAccessibleToSpecificRole ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsQuantityEditable", (object)isQuantityEditable ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsCommissionApplicable", (object)isCommissionApplicable ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsSingleQuantityItem", (object)isSingleQuantityItem ?? DBNull.Value));
                parameters.Add(new SqlParameter("@SingleQuanityValue", (object)singleQuantityValue ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsUserImageAllowed", (object)isUserImageAllowed ?? DBNull.Value));
                parameters.Add(new SqlParameter("@Features", (object)features ?? DBNull.Value));

                parameters.Add(new SqlParameter("@ImageToBeUpdated", imageToBeUpdated));

                parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "[dbo].[ManageMstMenuItem]",
                    parameters
                );

                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex; // correct exception handling
            }
        }

        
        public static int ManageSalesLogName(string name, bool isActive, int id)
        {
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                SqlParameter returnSP = new SqlParameter { };
                returnSP.Direction = ParameterDirection.ReturnValue;

                Parameters.Add(new SqlParameter { ParameterName = "@Name", Value = name });
                Parameters.Add(new SqlParameter { ParameterName = "@IsActive", Value = isActive });
                Parameters.Add(new SqlParameter { ParameterName = "@ID", Value = id });

                Parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(CommandType.StoredProcedure, "[dbo].[ManageSalesLogName]", Parameters);
                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int ManageSalesLogResource(int salesLogNameId, int resourceNameId, double target, bool isActive, int id)
        {
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                SqlParameter returnSP = new SqlParameter { };
                returnSP.Direction = ParameterDirection.ReturnValue;

                Parameters.Add(new SqlParameter { ParameterName = "@SalesLogNameId", Value = salesLogNameId });
                Parameters.Add(new SqlParameter { ParameterName = "@ResourceNameId", Value = resourceNameId });
                Parameters.Add(new SqlParameter { ParameterName = "@DailyTarget", Value = target });
                Parameters.Add(new SqlParameter { ParameterName = "@IsActive", Value = isActive });
                Parameters.Add(new SqlParameter { ParameterName = "@ID", Value = id });

                Parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(CommandType.StoredProcedure, "[dbo].[ManageSalesLogResource]", Parameters);
                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int ManageSalesLogCaptain(int salesLogNameId, int appUserId, bool isActive, long id)
        {
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                SqlParameter returnSP = new SqlParameter { };
                returnSP.Direction = ParameterDirection.ReturnValue;

                Parameters.Add(new SqlParameter { ParameterName = "@SalesLogNameId", Value = salesLogNameId });
                Parameters.Add(new SqlParameter { ParameterName = "@AppUserId", Value = appUserId });
                Parameters.Add(new SqlParameter { ParameterName = "@IsActive", Value = isActive });
                Parameters.Add(new SqlParameter { ParameterName = "@ID", Value = id });

                Parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(CommandType.StoredProcedure, "[dbo].[ManageSalesLogCaptain]", Parameters);
                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        public static int ManageAppUser(int roleId, string userName, string contactNo, string password, string fname, string name, bool isActive, int id)
        {
            
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                SqlParameter returnSP = new SqlParameter { };
                returnSP.Direction = ParameterDirection.ReturnValue;

                Parameters.Add(new SqlParameter { ParameterName = "@RoleId", Value = roleId });
                Parameters.Add(new SqlParameter { ParameterName = "@UserName", Value = userName });
                Parameters.Add(new SqlParameter { ParameterName = "@ContactNumber", Value = contactNo });
                Parameters.Add(new SqlParameter { ParameterName = "@Password", Value = password });
                Parameters.Add(new SqlParameter { ParameterName = "@FName", Value = fname });
                Parameters.Add(new SqlParameter { ParameterName = "@Name", Value = name });
                Parameters.Add(new SqlParameter { ParameterName = "@IsActive", Value = isActive });
                Parameters.Add(new SqlParameter { ParameterName = "@ID", Value = id });
                Parameters.Add(returnSP);
                 DBHelper.ExecuteNonQuery(CommandType.StoredProcedure, "[dbo].[AppUserInsertNew]", Parameters);
                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int ChangePassword(string userId, string password, string newPassword)
        {
            try
            {
                List<SqlParameter> Parameters = new List<SqlParameter>();
                SqlParameter returnSP = new SqlParameter { };
                returnSP.Direction = ParameterDirection.ReturnValue;

                Parameters.Add(new SqlParameter { ParameterName = "@vOldPassword", Value = password });
                Parameters.Add(new SqlParameter { ParameterName = "@vNewPassword", Value = newPassword });
                Parameters.Add(new SqlParameter { ParameterName = "@uAssociateID", Value = userId });
                Parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(CommandType.StoredProcedure, "[dbo].[prcChangePassword]", Parameters);
                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataTable GetAllCustomer()
        {
            try
            {
                string sql = "Select (FirstName + ' ' + LastName) as Name, * from Customer";
                return DBHelper.ExecuteDataTable(sql);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable GetAllCategory()
        {
            try
            {
                string sql = "Select * From Category Order By Name";
                return DBHelper.ExecuteDataTable(sql);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable GetAllActiveCategory()
        {
            try
            {
                string sql = "Select * From Category Where IsActive = 1 Order By ID";
                return DBHelper.ExecuteDataTable(sql);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // LocationOS
        public static int ManageLocationOS(int id, string name, bool isActive)
        {
            int result = 0;

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@ID", id));
                parameters.Add(new SqlParameter("@Name", name));
                parameters.Add(new SqlParameter("@IsActive", isActive));

                result = Convert.ToInt32(
                    DBHelper.ExecuteScalar(
                        CommandType.StoredProcedure,
                        "[dbo].[ManageLocationOS]",
                        parameters
                    )
                );
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }

        public static int ManageLocationWithUser(int locationOSId, DataTable userTable)
        {
            int result = 0;

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                // Location ID
                parameters.Add(new SqlParameter("@LocationOSId", locationOSId));

                // Table Valued Parameter
                SqlParameter tvpParam = new SqlParameter("@UserList", userTable);
                tvpParam.SqlDbType = SqlDbType.Structured;
                tvpParam.TypeName = "dbo.UserIdTableType"; // IMPORTANT

                parameters.Add(tvpParam);

                result = Convert.ToInt32(
                    DBHelper.ExecuteScalar(
                        CommandType.StoredProcedure,
                        "dbo.ManageLocationOSUserMapping",
                        parameters
                    )
                );
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }

        public static int ManageLocationWithTableCategory(int locationOSId, DataTable resourceTable)
        {
            int result = 0;

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@LocationOSId", locationOSId));

                SqlParameter tvpParam = new SqlParameter("@ResourceList", resourceTable);
                tvpParam.SqlDbType = SqlDbType.Structured;
                tvpParam.TypeName = "dbo.ResourceIdTableType";

                parameters.Add(tvpParam);

                DataTable dt = DBHelper.ExecuteDataTable(
                    CommandType.StoredProcedure,
                    "dbo.ManageLocationOSResourceMapping",
                    parameters
                );

                result = Convert.ToInt32(dt.Rows[0]["Result"]);

                // ✅ CHANGE THIS LINE
                //result = DBHelper.ExecuteNonQuery(
                //    CommandType.StoredProcedure,
                //    "dbo.ManageLocationOSResourceMapping",
                //    parameters
                //);
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }

        public static int ManageLocationWithCategory(int locationOSId, DataTable categoryTable)
        {
            int result = 0;

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                // Location ID
                parameters.Add(new SqlParameter("@LocationOSId", locationOSId));

                // TVP (Category List)
                SqlParameter tvpParam = new SqlParameter("@CategoryList", categoryTable);
                tvpParam.SqlDbType = SqlDbType.Structured;
                tvpParam.TypeName = "dbo.CategoryIdTableType";

                parameters.Add(tvpParam);

                // Call correct stored procedure
                DataTable dt = DBHelper.ExecuteDataTable(
                    CommandType.StoredProcedure,
                    "dbo.ManageLocationOSCategoryMapping",
                    parameters
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    result = Convert.ToInt32(dt.Rows[0]["Result"]);
                }
            }
            catch
            {
                throw;
            }

            return result;
        }

        public static int ManageOrderType(
        int id,
        string name,
        string nameLocal,
        bool isActive,

        bool? isStandard,
        bool? isForPromotion,
        bool? lockResourceCheck,
        bool? isMenuCategorySpecific,
        bool? isCouponBased,
        bool? taxToBeCalculated,
        bool? customerCopyToBePrinted,

        string colorCode,
        string imageIcon
        )
            {
                int result = 0;

                try
                {
                    List<SqlParameter> parameters = new List<SqlParameter>();

                    parameters.Add(new SqlParameter("@Id", id));
                    parameters.Add(new SqlParameter("@Name", name));
                    parameters.Add(new SqlParameter("@NameLocal", nameLocal));
                    parameters.Add(new SqlParameter("@IsActive", isActive));

                    parameters.Add(new SqlParameter("@IsStandard", (object)isStandard ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@IsForPromotion", (object)isForPromotion ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@LockResourceCheck", (object)lockResourceCheck ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@IsMenuCategorySpecific", (object)isMenuCategorySpecific ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@IsCouponBased", (object)isCouponBased ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@TaxToBeCalculated", (object)taxToBeCalculated ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@CustomerCopyToBePrinted", (object)customerCopyToBePrinted ?? DBNull.Value));

                    parameters.Add(new SqlParameter("@ColorCode", (object)colorCode ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@ImageIcon", (object)imageIcon ?? DBNull.Value));

                // Execute SP (returns scalar via RETURN)
                DataTable dt = DBHelper.ExecuteDataTable(
                CommandType.StoredProcedure,
                "dbo.ManageOrderType",
                parameters
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    result = Convert.ToInt32(dt.Rows[0]["Result"]);
                }
                //result = DBHelper.ExecuteNonQuery(
                //    CommandType.StoredProcedure,
                //    "dbo.ManageOrderType",
                //    parameters
                //);
            }
                catch
                {
                    throw;
                }

                return result;
            }

        public static int ManageTier(
    int id,
    string name,
    DateTime? startDate,
    TimeSpan? startTime,
    DateTime? endDate,
    TimeSpan? endTime,
    bool? isDateBound,
    bool? isTimeBound,
    bool? currentlyApplicable,
    string colorCode
    )
            {
                int result = 0;

                try
                {
                    List<SqlParameter> parameters = new List<SqlParameter>();

                    parameters.Add(new SqlParameter("@Id", id));
                    parameters.Add(new SqlParameter("@Name", (object)name ?? DBNull.Value));

                    parameters.Add(new SqlParameter("@StartDate", (object)startDate ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@StartTime", (object)startTime ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@EndDate", (object)endDate ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@EndTime", (object)endTime ?? DBNull.Value));

                    parameters.Add(new SqlParameter("@IsDateBound", (object)isDateBound ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@IsTimeBound", (object)isTimeBound ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@CurrentlyApplicable", (object)currentlyApplicable ?? DBNull.Value));

                    parameters.Add(new SqlParameter("@ColorCode", (object)colorCode ?? DBNull.Value));

                    object obj = DBHelper.ExecuteScalar(
                        CommandType.StoredProcedure,
                        "dbo.ManageMstTier",
                        parameters
                    );

                    if (obj != null)
                    {
                        result = Convert.ToInt32(obj);
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }

                return result;
            }

        public static int ManageMenu(
        int id,
        int orderTypeId,
        int tierId,
        int categoryId,
        int menuItemId,
        bool? isDiscountApplicable,
        double? maxDiscount,
        decimal unitPrice,
        string shortcutCode,
        bool? isActive,
        int? createdBy
        )
            {
                int result = 0;

                try
                {
                    List<SqlParameter> parameters = new List<SqlParameter>();

                    parameters.Add(new SqlParameter("@Id", id));
                    parameters.Add(new SqlParameter("@OrderTypeId", orderTypeId));
                    parameters.Add(new SqlParameter("@TierId", tierId));
                    parameters.Add(new SqlParameter("@CategoryId", categoryId));
                    parameters.Add(new SqlParameter("@MenuItemId", menuItemId));

                    parameters.Add(new SqlParameter("@IsDiscountApplicable", (object)isDiscountApplicable ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@MaxDiscount", (object)maxDiscount ?? DBNull.Value));

                    parameters.Add(new SqlParameter("@UnitPrice", unitPrice));
                    parameters.Add(new SqlParameter("@ShortcutCode", (object)shortcutCode ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@IsActive", (object)isActive ?? DBNull.Value));
                    parameters.Add(new SqlParameter("@CreatedBy", (object)createdBy ?? DBNull.Value));

                    object obj = DBHelper.ExecuteScalar(
                        CommandType.StoredProcedure,
                        "dbo.ManageMstMenu",
                        parameters
                    );

                    if (obj != null)
                    {
                        result = Convert.ToInt32(obj);
                    }
                }
                catch (Exception)
                {
                    throw;
                }

                return result;
            }

        public static int UpdateMenu(
    int id,
    bool? isDiscountApplicable,
    double? maxDiscount,
    decimal unitPrice,
    string shortcutCode,
    bool? isActive)
        {
            int result = 0;

            try
            {
                List<SqlParameter> parameters =
                    new List<SqlParameter>();

                parameters.Add(new SqlParameter("@Id", id));
                parameters.Add(new SqlParameter("@IsDiscountApplicable", (object)isDiscountApplicable ?? DBNull.Value));
                parameters.Add(new SqlParameter("@MaxDiscount", (object)maxDiscount ?? DBNull.Value));
                parameters.Add(new SqlParameter("@UnitPrice", unitPrice));
                parameters.Add(new SqlParameter("@ShortcutCode", (object)shortcutCode ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsActive", (object)isActive ?? DBNull.Value));

                object obj = DBHelper.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "dbo.ManageUpdateMenu",
                    parameters);

                if (obj != null)
                {
                    result = Convert.ToInt32(obj);
                }
            }
            catch
            {
                throw;
            }

            return result;
        }

        public static int ManageCompany(
    int id,
    string licenseeName,
    string address,
    string currency,
    string currencySymbol,
    string receiptHeaderLogo,
    string receiptHeader,
    string receiptFooter,
    string receiptFooterTail,
    DateTime? licenseValidTill,
    bool? staffCommissionApplicable,
    bool? agentCommissionApplicable,
    bool? defaultCustomerReceiptWithPrevious,
    int? cashierCopyCount)
        {
            int result = 0;

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@ID", id));
                parameters.Add(new SqlParameter("@LicenseeName", (object)licenseeName ?? DBNull.Value));
                parameters.Add(new SqlParameter("@Address", (object)address ?? DBNull.Value));
                parameters.Add(new SqlParameter("@Currency", (object)currency ?? DBNull.Value));
                parameters.Add(new SqlParameter("@CurrencySymbol", (object)currencySymbol ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ReceiptHeaderLogo", (object)receiptHeaderLogo ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ReceiptHeader", (object)receiptHeader ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ReceiptFooter", (object)receiptFooter ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ReceiptFooterTail", (object)receiptFooterTail ?? DBNull.Value));
                parameters.Add(new SqlParameter("@LicenseValidTill", (object)licenseValidTill ?? DBNull.Value));
                parameters.Add(new SqlParameter("@StaffCommissionApplicable", (object)staffCommissionApplicable ?? DBNull.Value));
                parameters.Add(new SqlParameter("@AgentCommissionApplicable", (object)agentCommissionApplicable ?? DBNull.Value));
                parameters.Add(new SqlParameter("@DefaultCustomerReceiptWithPrevious", (object)defaultCustomerReceiptWithPrevious ?? DBNull.Value));
                parameters.Add(new SqlParameter("@CashierCopyCount", (object)cashierCopyCount ?? DBNull.Value));

                object obj = DBHelper.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "dbo.ManageCompany",
                    parameters
                );

                if (obj != null)
                {
                    result = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }

        public static int ManageTax(
    int id,
    int? taxTypeId,
    string taxName,
    double? taxValue,
    bool? isPercentageBased,
    bool? isInclusive,
    bool isActive,
    bool? isCharge,
    int? calculationOrder,
    bool? calculateBeforeTax,
    bool? isMandatory)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                SqlParameter returnSP = new SqlParameter
                {
                    Direction = ParameterDirection.ReturnValue
                };

                parameters.Add(new SqlParameter("@ID", id));
                parameters.Add(new SqlParameter("@TaxTypeId", (object)taxTypeId ?? DBNull.Value));
                parameters.Add(new SqlParameter("@TaxName", (object)taxName ?? DBNull.Value));
                parameters.Add(new SqlParameter("@TaxValue", (object)taxValue ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsPercentageBased", (object)isPercentageBased ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsInclusive", (object)isInclusive ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsActive", isActive));
                parameters.Add(new SqlParameter("@IsCharge", (object)isCharge ?? DBNull.Value));
                parameters.Add(new SqlParameter("@CalculationOrder", (object)calculationOrder ?? DBNull.Value));
                parameters.Add(new SqlParameter("@CalculateBeforeTax", (object)calculateBeforeTax ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsMandatory", (object)isMandatory ?? DBNull.Value));

                parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "[dbo].[ManageMstTax]",   // ✅ updated SP name
                    parameters
                );

                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static int ManageTaxCategoryMapping(int taxId, DataTable categoryTable)
        {
            int result = 0;

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                // ✅ Tax ID (changed from CategoryId)
                parameters.Add(new SqlParameter("@TaxId", taxId));

                // ✅ TVP (Category List)
                SqlParameter tvpParam = new SqlParameter("@CategoryList", categoryTable);
                tvpParam.SqlDbType = SqlDbType.Structured;
                tvpParam.TypeName = "dbo.CategoryIdTaxTableType"; // ✅ updated type

                parameters.Add(tvpParam);

                // ✅ Call NEW Stored Procedure
                DataTable dt = DBHelper.ExecuteDataTable(
                    CommandType.StoredProcedure,
                    "dbo.ManageTaxCategoryMapping", // ✅ updated SP name
                    parameters
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    result = Convert.ToInt32(dt.Rows[0]["Result"]);
                }
            }
            catch
            {
                throw; // keep stack trace clean
            }

            return result;
        }

        public static int UpdateCategoryTaxStatus(int id, bool isActive)
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", id),
                new SqlParameter("@IsActive", isActive)
            };

            DataTable dt = DBHelper.ExecuteDataTable(
                CommandType.StoredProcedure,
                "dbo.UpdateCategoryTaxStatus",
                parameters
            );

            return (dt != null && dt.Rows.Count > 0)
                ? Convert.ToInt32(dt.Rows[0]["Result"])
                : 0;
        }

        public static int ManageStockProduct(
    int id,
    string name,
    string unitOfTransaction,
    double? conversionFactor,
    string alternateUnit,
    int? masterCategoryId,
    bool isActive, decimal price, int createdBy)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                SqlParameter returnSP = new SqlParameter
                {
                    Direction = ParameterDirection.ReturnValue
                };

                parameters.Add(new SqlParameter("@ID", id));
                parameters.Add(new SqlParameter("@Name", (object)name ?? DBNull.Value));
                parameters.Add(new SqlParameter("@UnitOfTransaction", (object)unitOfTransaction ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ConversionFactor", (object)conversionFactor ?? DBNull.Value));
                parameters.Add(new SqlParameter("@AlternateUnit", (object)alternateUnit ?? DBNull.Value));
                parameters.Add(new SqlParameter("@MasterCategoryID", (object)masterCategoryId ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsActive", isActive));
                parameters.Add(new SqlParameter("@Price", price));
                parameters.Add(new SqlParameter("@CreatedBy", createdBy));

                parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "[dbo].[ManageMstStockProducts]", // ✅ Correct SP
                    parameters
                );

                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static int ManageProductReceipe(
    int id,
    int? categoryId,
    int? subCategoryId,
    int? stockProductId,
    double? qty,
    string unitOfTransaction,
    double? qtyConsumed,
    string unitConsumed,
    int? masterCategoryId,
    bool isActive)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                SqlParameter returnSP = new SqlParameter
                {
                    Direction = ParameterDirection.ReturnValue
                };

                parameters.Add(new SqlParameter("@ID", id));
                parameters.Add(new SqlParameter("@CategoryID", (object)categoryId ?? DBNull.Value));
                parameters.Add(new SqlParameter("@SubCategoryID", (object)subCategoryId ?? DBNull.Value));
                parameters.Add(new SqlParameter("@StockProductID", (object)stockProductId ?? DBNull.Value));
                parameters.Add(new SqlParameter("@Qty", (object)qty ?? DBNull.Value));
                parameters.Add(new SqlParameter("@UnitOfTransaction", (object)unitOfTransaction ?? DBNull.Value));
                parameters.Add(new SqlParameter("@Qty_Consumed", (object)qtyConsumed ?? DBNull.Value));
                parameters.Add(new SqlParameter("@Unit_Consumed", (object)unitConsumed ?? DBNull.Value));
                parameters.Add(new SqlParameter("@MasterCategoryID", (object)masterCategoryId ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsActive", isActive));

                parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "[dbo].[ManageMstProductReceipe]", // ✅ Correct SP
                    parameters
                );

                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int ManageAppUserRole(
    int appUserId,
    string fullName,
    string code,
    string contactNumber,
    string loginPIN,
    bool isActive,
    int roleId,
    int? createdBy,
    int? modifiedBy)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                SqlParameter returnSP = new SqlParameter
                {
                    ParameterName = "@ReturnValue",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.ReturnValue
                };

                parameters.Add(new SqlParameter("@AppUserId", appUserId));
                parameters.Add(new SqlParameter("@FullName", (object)fullName ?? DBNull.Value));
                parameters.Add(new SqlParameter("@Code", (object)code ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ContactNumber", (object)contactNumber ?? DBNull.Value));
                parameters.Add(new SqlParameter("@LoginPIN", (object)loginPIN ?? DBNull.Value));
                parameters.Add(new SqlParameter("@IsActive", isActive));
                parameters.Add(new SqlParameter("@RoleId", roleId));
                parameters.Add(new SqlParameter("@CreatedBy", (object)createdBy ?? DBNull.Value));
                parameters.Add(new SqlParameter("@ModifiedBy", (object)modifiedBy ?? DBNull.Value));

                parameters.Add(returnSP);

                DBHelper.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "[dbo].[ManageAppUserRole]",
                    parameters
                );

                return Convert.ToInt32(returnSP.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}