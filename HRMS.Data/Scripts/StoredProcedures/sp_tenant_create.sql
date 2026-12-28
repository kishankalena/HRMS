CREATE PROCEDURE SP_Tenant_Create
(@TenantCode           NVARCHAR(50),
@CompanyName           NVARCHAR(200),
@CompanyShortName      NVARCHAR(100) = NULL,
@ContactPerson         NVARCHAR(150) = NULL,
@Email                 NVARCHAR(150),
@PhoneNumber           NVARCHAR(20)  = NULL,
@Website               NVARCHAR(200) = NULL,
@Address               NVARCHAR(500) = NULL,
@City                  NVARCHAR(100) = NULL,
@State                 NVARCHAR(100) = NULL,
@Country               NVARCHAR(100) = NULL,
@Pincode               NVARCHAR(20)  = NULL,
@GSTNumber             NVARCHAR(20)  = NULL,
@PANNumber             NVARCHAR(20)  = NULL,
@CINNumber             NVARCHAR(30)  = NULL,
@LogoPath              NVARCHAR(500) = NULL,
@TimeZone              NVARCHAR(100),
@CurrencyCode          NVARCHAR(10),
@SubscriptionPlanId    BIGINT        = NULL,
@SubscriptionStartDate DATETIME2     = NULL,
@SubscriptionEndDate   DATETIME2     = NULL,
@IsActive              BIT           = 1,
@CreatedBy             BIGINT        = NULL)
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY
		IF EXISTS(SELECT 1 FROM tbl_tenant WHERE TenantCode = @TenantCode)
		BEGIN
			SELECT 409 AS Status, 'Tenant code already exists.' AS Message, CAST(NULL AS BIGINT) AS Data;
			RETURN;
		END

		IF EXISTS (SELECT 1 FROM tbl_Tenant WHERE Email = @Email AND IsDeleted = 0)
        BEGIN
            SELECT 409 AS Status, 'Email already exists.' AS Message, CAST(NULL AS BIGINT) AS Data;
            RETURN;
        END

		IF @SubscriptionStartDate IS NOT NULL AND @SubscriptionEndDate IS NOT NULL AND @SubscriptionEndDate < @SubscriptionStartDate
        BEGIN
            SELECT 400 AS Status,
                   'Subscription end date cannot be before start date.' AS Message,
                   CAST(NULL AS BIGINT) AS Data;
            RETURN;
        END

		INSERT INTO tbl_Tenant
        (
            TenantCode, CompanyName, CompanyShortName,
            ContactPerson, Email, PhoneNumber, Website,
            Address, City, State, Country, Pincode,
            GSTNumber, PANNumber, CINNumber,
            LogoPath, TimeZone, CurrencyCode,
            SubscriptionPlanId, SubscriptionStartDate, SubscriptionEndDate,
            IsActive, IsDeleted,
            CreatedDate, CreatedBy
        )
        VALUES
        (
            @TenantCode, @CompanyName, @CompanyShortName,
            @ContactPerson, @Email, @PhoneNumber, @Website,
            @Address, @City, @State, @Country, @Pincode,
            @GSTNumber, @PANNumber, @CINNumber,
            @LogoPath, @TimeZone, @CurrencyCode,
            @SubscriptionPlanId, @SubscriptionStartDate, @SubscriptionEndDate,
            @IsActive, 0,
            GETDATE(), @CreatedBy
        );

        SELECT 200 AS Status, 'Tenant created successfully.' AS Message, SCOPE_IDENTITY() AS Data;  

	END TRY
	BEGIN CATCH
		IF ERROR_MESSAGE() IN (4009,40010)
			SELECT 409 AS Status,'Duplicate record found.' AS Message,CAST(NULL AS BIGINT) AS Data;
		ELSE
			SELECT 500 AS Status, ERROR_MESSAGE() AS Message, CAST(NULL AS BIGINT) AS Data;
	END CATCH
END

GO
CREATE OR ALTER PROCEDURE Get_State
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY
		   SELECT * FROM STATES;
	END TRY
	BEGIN CATCH
	   SELECT 0 AS Status, ERROR_MESSAGE() AS Message;
	END CATCH
END
