namespace Application.Modules.EmployeePayroll.Queries
{
    public static class EmployeePayrollSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].EmployeePayroll 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].EmployeePayroll";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[EmployeePayroll]
                      (
                          CreatedBy,
                         CreatedDate,
                         PayslipCode,
                         PlantId,
                         FacultyOrStaffId,
                         PayMonth,
                         BasicPay,
                         HraAllowance,
                         DaAllowance,
                         TaxDeduction,
                         PfDeduction,
                         NetSalary,
                         PayrollStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @PayslipCode,
                         @PlantId,
                         @FacultyOrStaffId,
                         @PayMonth,
                         @BasicPay,
                         @HraAllowance,
                         @DaAllowance,
                         @TaxDeduction,
                         @PfDeduction,
                         @NetSalary,
                         @PayrollStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].EmployeePayroll 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  PayslipCode = @PayslipCode,
                  PlantId = @PlantId,
                  FacultyOrStaffId = @FacultyOrStaffId,
                  PayMonth = @PayMonth,
                  BasicPay = @BasicPay,
                  HraAllowance = @HraAllowance,
                  DaAllowance = @DaAllowance,
                  TaxDeduction = @TaxDeduction,
                  PfDeduction = @PfDeduction,
                  NetSalary = @NetSalary,
                  PayrollStatus = @PayrollStatus 
               WHERE ID = @ID";

        #endregion

        #region EmployeePayrollForm POST & PUT
        public static string CreateEmployeePayrollForm => 
                    @"INSERT INTO [app].[EmployeePayroll]
                      (
                          PayslipCode,
                        PlantId,
                        FacultyOrStaffId,
                        PayMonth,
                        BasicPay,
                        HraAllowance,
                        DaAllowance,
                        TaxDeduction,
                        PfDeduction,
                        NetSalary,
                        PayrollStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @PayslipCode,
                        @PlantId,
                        @FacultyOrStaffId,
                        @PayMonth,
                        @BasicPay,
                        @HraAllowance,
                        @DaAllowance,
                        @TaxDeduction,
                        @PfDeduction,
                        @NetSalary,
                        @PayrollStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateEmployeePayrollForm => 
                      @"UPDATE [app].EmployeePayroll 
                        SET 
                           PayslipCode = @PayslipCode,
                           PlantId = @PlantId,
                           FacultyOrStaffId = @FacultyOrStaffId,
                           PayMonth = @PayMonth,
                           BasicPay = @BasicPay,
                           HraAllowance = @HraAllowance,
                           DaAllowance = @DaAllowance,
                           TaxDeduction = @TaxDeduction,
                           PfDeduction = @PfDeduction,
                           NetSalary = @NetSalary,
                           PayrollStatus = @PayrollStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[EmployeePayroll]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT EmployeePayroll.*,
                         EmployeePayroll.PayslipCode,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         FacultyMember_alias2.FullName AS FacultyOrStaffId_FacultyMember,
                         EmployeePayroll.PayMonth,
                         EmployeePayroll.BasicPay,
                         EmployeePayroll.NetSalary,
                         EmployeePayroll.PayrollStatus
                    FROM [app].[EmployeePayroll] EmployeePayroll
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON EmployeePayroll.PlantId = Campus_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                        ON EmployeePayroll.FacultyOrStaffId = FacultyMember_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT EmployeePayroll.ID)
                     FROM [app].[EmployeePayroll] EmployeePayroll
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON EmployeePayroll.PlantId = Campus_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                        ON EmployeePayroll.FacultyOrStaffId = FacultyMember_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 52
        public static string BaseQuery_EmployeePayrollListProfile => 
                  @"SELECT
                         DISTINCT EmployeePayroll.ID,
                         EmployeePayroll.PayslipCode,
                         EmployeePayroll.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         EmployeePayroll.FacultyOrStaffId,
                         FacultyMember_alias2.FullName AS FacultyOrStaffId_FacultyMember,
                         EmployeePayroll.PayMonth,
                         EmployeePayroll.BasicPay,
                         EmployeePayroll.NetSalary,
                         EmployeePayroll.PayrollStatus
                    FROM [app].[EmployeePayroll] EmployeePayroll
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON EmployeePayroll.PlantId = Campus_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                            ON EmployeePayroll.FacultyOrStaffId = FacultyMember_alias2.ID
                    ";
        public static string CountQuery_EmployeePayrollListProfile => 
                  @"SELECT COUNT(DISTINCT EmployeePayroll.ID)
                    FROM [app].[EmployeePayroll] EmployeePayroll
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON EmployeePayroll.PlantId = Campus_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                            ON EmployeePayroll.FacultyOrStaffId = FacultyMember_alias2.ID
                    ";
        #endregion

    }
}
