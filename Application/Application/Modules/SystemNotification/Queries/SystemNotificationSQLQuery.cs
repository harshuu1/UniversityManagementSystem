namespace Application.Modules.SystemNotification.Queries
{
    public static class SystemNotificationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       SystemNotification.*, 
                       STRING_AGG(CAST(ms_TargetCampuses.ID AS VARCHAR), ',') AS TargetCampuses_CampusIds
                   FROM [app].SystemNotification
                   
                   LEFT JOIN [app].SystemNotification_TargetCampuses msm_TargetCampuses 
                        ON msm_TargetCampuses.SystemNotificationID = SystemNotification.ID

                   LEFT JOIN [app].Campus ms_TargetCampuses
                        ON ms_TargetCampuses.ID = msm_TargetCampuses.CampusID
                   WHERE SystemNotification.ID = @ID
                   GROUP BY SystemNotification.ID, SystemNotification.CreatedBy, SystemNotification.ModifiedBy, SystemNotification.CreatedDate, SystemNotification.ModifiedDate, SystemNotification.NoticeCode, SystemNotification.Title, SystemNotification.Message, SystemNotification.NoticeCategory, SystemNotification.DeliveryChannel, SystemNotification.TargetAudience, SystemNotification.NoticeColor, SystemNotification.SentAt, SystemNotification.IsUrgent, SystemNotification.NoticeCode, SystemNotification.Title, SystemNotification.Message, SystemNotification.NoticeCategory, SystemNotification.DeliveryChannel, SystemNotification.TargetAudience, SystemNotification.NoticeColor, SystemNotification.SentAt, SystemNotification.IsUrgent";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].SystemNotification";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[SystemNotification]
                      (
                          CreatedBy,
                         CreatedDate,
                         NoticeCode,
                         Title,
                         Message,
                         NoticeCategory,
                         DeliveryChannel,
                         TargetAudience,
                         NoticeColor,
                         SentAt,
                         IsUrgent
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @NoticeCode,
                         @Title,
                         @Message,
                         @NoticeCategory,
                         @DeliveryChannel,
                         @TargetAudience,
                         @NoticeColor,
                         @SentAt,
                         @IsUrgent
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].SystemNotification 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  NoticeCode = @NoticeCode,
                  Title = @Title,
                  Message = @Message,
                  NoticeCategory = @NoticeCategory,
                  DeliveryChannel = @DeliveryChannel,
                  TargetAudience = @TargetAudience,
                  NoticeColor = @NoticeColor,
                  SentAt = @SentAt,
                  IsUrgent = @IsUrgent 
               WHERE ID = @ID";

        #endregion

        #region SystemNotificationForm POST & PUT
        public static string CreateSystemNotificationForm => 
                    @"INSERT INTO [app].[SystemNotification]
                      (
                          NoticeCode,
                        Title,
                        Message,
                        NoticeCategory,
                        DeliveryChannel,
                        TargetAudience,
                        NoticeColor,
                        SentAt,
                        IsUrgent,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @NoticeCode,
                        @Title,
                        @Message,
                        @NoticeCategory,
                        @DeliveryChannel,
                        @TargetAudience,
                        @NoticeColor,
                        @SentAt,
                        @IsUrgent,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateSystemNotificationForm => 
                      @"UPDATE [app].SystemNotification 
                        SET 
                           NoticeCode = @NoticeCode,
                           Title = @Title,
                           Message = @Message,
                           NoticeCategory = @NoticeCategory,
                           DeliveryChannel = @DeliveryChannel,
                           TargetAudience = @TargetAudience,
                           NoticeColor = @NoticeColor,
                           SentAt = @SentAt,
                           IsUrgent = @IsUrgent,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[SystemNotification]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries SystemNotification_TargetCampuses
        public static string InsertSystemNotification_TargetCampusesMappings => "INSERT INTO [app].[SystemNotification_TargetCampuses] (SystemNotificationID, [CampusID]) VALUES (@SystemNotificationID, @CampusID)";
        public static string DeleteSystemNotification_TargetCampusesMappingsBySystemNotificationId => "DELETE FROM [app].[SystemNotification_TargetCampuses] WHERE SystemNotificationID = @SystemNotificationID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT SystemNotification.*,
                         SystemNotification.NoticeCode,
                         SystemNotification.Title,
                         SystemNotification.NoticeCategory,
                         SystemNotification.DeliveryChannel,
                         SystemNotification.TargetAudience,
                         SystemNotification.SentAt,
                         SystemNotification.IsUrgent
                    FROM [app].[SystemNotification] SystemNotification
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT SystemNotification.ID)
                     FROM [app].[SystemNotification] SystemNotification
                     
                     ";
        #endregion

        #region LIST PROFILE 15
        public static string BaseQuery_SystemNotificationListProfile => 
                  @"SELECT
                         DISTINCT SystemNotification.ID,
                         SystemNotification.NoticeCode,
                         SystemNotification.Title,
                         SystemNotification.NoticeCategory,
                         SystemNotification.DeliveryChannel,
                         SystemNotification.TargetAudience,
                         SystemNotification.SentAt,
                         SystemNotification.IsUrgent
                    FROM [app].[SystemNotification] SystemNotification
                    
                    ";
        public static string CountQuery_SystemNotificationListProfile => 
                  @"SELECT COUNT(DISTINCT SystemNotification.ID)
                    FROM [app].[SystemNotification] SystemNotification
                    
                    ";
        #endregion

    }
}
