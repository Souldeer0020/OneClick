using OneClickData.Model;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace One_Click_Update
{
    public class SchemaFix
    {
        public SchemaFix(SqlConnection Con)
        {
            string commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CountPerSession'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CountPerSession int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CashPaid'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CashPaid decimal(18,3) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'IsCountPerSession'
                                 )
                                 begin
								 alter table tbl_branches
                                 add IsCountPerSession bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'DayStartTime'
                                 )
                                 begin
								 alter table tbl_branches
                                 add DayStartTime time(7) null default ('00:00:00') ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'DayEndTime'
                                 )
                                 begin
								 alter table tbl_branches
                                 add DayEndTime time(7) null default ('23:59:59') ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowPaymentScreen'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowPaymentScreen bit null default (0) ;
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowSessionTotal'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowSessionTotal bit null default (1) ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowVisaPayment'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowVisaPayment bit null default (1) ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowPaymentType'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowPaymentType bit null default (1) ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[View_SoldItems]'))
                            EXEC dbo.sp_executesql @statement = N'CREATE VIEW [dbo].[View_SoldItems]
                            AS
                            SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PriceList, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                                                     CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.Quantity * - 1 ELSE dbo.tbl_sale_bill_transactions.Quantity END AS Quantity, 
                                                     CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.TotalPrice * - 1 ELSE dbo.tbl_sale_bill_transactions.TotalPrice END AS TotalPrice, dbo.tbl_SaleBills.Count, dbo.tbl_SaleBills.Client_Id, dbo.tbl_SaleBills.type, 
                                                     dbo.tbl_SaleBills.is_refund, dbo.tbl_SaleBills.Session_Id, dbo.tbl_SaleBills.User_Id, dbo.tbl_SaleBills.SalaCaptinId, dbo.tbl_SaleBills.DeliveryManId, dbo.tbl_SaleBills.BranchId, dbo.tbl_SaleBills.IsDeleted, 
                                                     dbo.tbl_SaleBills.TableId, dbo.tbl_SaleBills.DailyCount, dbo.tbl_SaleBills.YearCount, dbo.tbl_SaleBills.Is_Cash, dbo.tbl_SaleBills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                                                     dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS SoldUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit
                            FROM            dbo.tbl_product INNER JOIN
                                                     dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                                                     dbo.tbl_sale_bill_transactions ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id INNER JOIN
                                                     dbo.tbl_SaleBills ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id INNER JOIN
                                                     dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                                                     dbo.tbl_units AS tbl_units_1 ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id
                            WHERE        (dbo.tbl_SaleBills.IsDeleted <> 1) OR
                                                     (dbo.tbl_SaleBills.IsDeleted IS NULL)'";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'ShowCategoryImage'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add ShowCategoryImage bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'AutoFinishTakeaway'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add AutoFinishTakeaway bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'AutoFinishDelivery'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add AutoFinishDelivery bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'AutoPrintTakeaway'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add AutoPrintTakeaway bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'ShowItemDiscountInSaleScreen'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add ShowItemDiscountInSaleScreen bit null default(0);
                                 end";

            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'isVisable'
                                 )
                                 begin
								 alter table tbl_categories
                                 add isVisable bit null default(1);
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[Date] [datetime] NOT NULL,
	[ManufactoringDate] [datetime] NULL,
	[EmployeeId] [nvarchar](50) NULL,
	[UserId] [nvarchar](50) NULL,
	[BranchId] [int] NULL,
    [Is_Deleted][bit] NULL,
 CONSTRAINT [PK_tbl_manufactoring] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring_produced_components](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[ManufactoringId] [nvarchar](50) NULL,
	[ComponentId] [nvarchar](50) NULL,
	[UnitId] [nvarchar](50) NULL,
	[Quantity] decimal(18,3) NULL,
 [Is_Deleted][bit] NULL,
 CONSTRAINT [PK_tbl_manufactoring_produced_components] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring_used_components](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[ManufactoringId] [nvarchar](50) NULL,
	[ComponentId] [nvarchar](50) NULL,
	[UnitId] [nvarchar](50) NULL,
	[Quantity] decimal(18,3) NULL,
 [Is_Deleted][bit] NULL,
 CONSTRAINT [PK_tbl_manufactoring_used_components] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_branches] FOREIGN KEY([BranchId])
REFERENCES [dbo].[tbl_branches] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[tbl_employees] ([ID])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_users] FOREIGN KEY([UserId])
REFERENCES [dbo].[tbl_users] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_component] FOREIGN KEY([ComponentId])
REFERENCES [dbo].[tbl_component] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_manufactoring] FOREIGN KEY([ManufactoringId])
REFERENCES [dbo].[tbl_manufactoring] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_manufactoring]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_units] FOREIGN KEY([UnitId])
REFERENCES [dbo].[tbl_units] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_component] FOREIGN KEY([ComponentId])
REFERENCES [dbo].[tbl_component] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_manufactoring] FOREIGN KEY([ManufactoringId])
REFERENCES [dbo].[tbl_manufactoring] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_manufactoring]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_units] FOREIGN KEY([UnitId])
REFERENCES [dbo].[tbl_units] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_units]

";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]')
                                          AND name = 'CasherFinalValue'
                                 )
                                 begin
								 alter table tbl_casher_sessions
                                 add CasherFinalValue decimal(18,3) null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"update tbl_casher_sessions set CasherFinalValue=FinalBalance where CasherFinalValue is null 
								 and FinalBalance is not null";

            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ItemsMenus]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[ItemsMenus](
                            	[Id] [int] IDENTITY(1,1) NOT NULL,
                            	[Name] [nvarchar](50) NOT NULL,
                             CONSTRAINT [PK_ItemsMenus] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END
                            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'MenuId'
                                 )
                                 begin
								 alter table tbl_categories
                                 add MenuId int null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[ItemsMenus]')
                                          AND name = 'EMenuMainCategoryId'
                                 )
                                 begin
								 alter table ItemsMenus
                                 add EMenuMainCategoryId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            //commandText = @"if not exists (select * from ItemsMenus)
            //                begin
            //                insert into ItemsMenus values (N'المنيو الرئيسية', null)

            //                end 
            //                if  exists (select * from tbl_categories where MenuId is null)
            //                begin
            //                update  tbl_categories set MenuId = (select min(Id) from ItemsMenus)
            //                end";
            //ExcuteNonQuery(Con, commandText);

             commandText = @"
IF NOT EXISTS (SELECT * FROM ItemsMenus)
BEGIN
    INSERT INTO ItemsMenus (Name)
    VALUES (N'المنيو الرئيسية')
END

IF EXISTS (SELECT * FROM tbl_categories WHERE MenuId IS NULL)
BEGIN
    UPDATE tbl_categories
    SET MenuId = (SELECT MIN(Id) FROM ItemsMenus)
END
";

            ExcuteNonQuery(Con, commandText);


            commandText = @"IF  NOT EXISTS (SELECT * FROM sys.objects 
                            WHERE object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroup]') AND type in (N'U'))
                            Begin
                            CREATE TABLE [dbo].[tbl_CategoriesGroup](
								[Id] [nvarchar](50) NOT NULL,
								[Name] [nvarchar](100) NOT NULL,
								[PrinterName] [nvarchar](50) NULL,
							 CONSTRAINT [PK_tbl_CategoriesGroup] PRIMARY KEY CLUSTERED 
								(
									[Id] ASC
								)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
								) ON [PRIMARY]
                            end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  NOT EXISTS (SELECT * FROM sys.objects 
                            WHERE object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroupItem]') AND type in (N'U'))
                            Begin
                            CREATE TABLE [dbo].[tbl_CategoriesGroupItem](
								[Id] [nvarchar](50) NOT NULL,
								[GroupId] [nvarchar](50) NOT NULL,
								[CategoryId] [nvarchar](50) NOT NULL,
							 CONSTRAINT [PK_tbl_CategoriesGroupItem] PRIMARY KEY CLUSTERED 
							(
								[Id] ASC
							)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
							) ON [PRIMARY]

							ALTER TABLE [dbo].[tbl_CategoriesGroupItem]  WITH CHECK ADD  CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_categories] FOREIGN KEY([CategoryId])
							REFERENCES [dbo].[tbl_categories] ([Id])
							ALTER TABLE [dbo].[tbl_CategoriesGroupItem] CHECK CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_categories]

							ALTER TABLE [dbo].[tbl_CategoriesGroupItem]  WITH CHECK ADD  CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_CategoriesGroup] FOREIGN KEY([GroupId])
							REFERENCES [dbo].[tbl_CategoriesGroup] ([Id])
							ALTER TABLE [dbo].[tbl_CategoriesGroupItem] CHECK CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_CategoriesGroup]
							end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'parent_Id'
                                 )
                                 begin
								 alter table tbl_product
                                 add parent_Id nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'size_Id'
                                 )
                                 begin
								 alter table tbl_product
                                 add size_Id nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_sizes]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_sizes](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[SizeName] [nvarchar](50) NOT NULL,
                             CONSTRAINT [PK_tbl_sizes] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]') AND type in (N'U'))
                           BEGIN
                           CREATE TABLE [dbo].[tbl_products_parents](
                           	[Id] [nvarchar](50) NOT NULL,
                           	[Name] [nvarchar](50) NOT NULL,
                           	[CategoryId] [nvarchar](50) NULL,
                           	[IsDeleted] [bit] NULL,
                            CONSTRAINT [PK_tbl_products_parents] PRIMARY KEY CLUSTERED 
                           (
                           	[Id] ASC
                           )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                           ) ON [PRIMARY]
                           END";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF_tbl_products_parents_IsDeleted]') AND type = 'D')
                            BEGIN
                            ALTER TABLE [dbo].[tbl_products_parents] ADD  CONSTRAINT [DF_tbl_products_parents_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
                            END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_products_parents_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]'))
                            ALTER TABLE [dbo].[tbl_products_parents]  WITH CHECK ADD  CONSTRAINT [FK_tbl_products_parents_tbl_categories] FOREIGN KEY([CategoryId])
                            REFERENCES [dbo].[tbl_categories] ([Id])";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_products_parents_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]'))
                            ALTER TABLE [dbo].[tbl_products_parents] CHECK CONSTRAINT [FK_tbl_products_parents_tbl_categories]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_products_parents_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]'))
                            ALTER TABLE [dbo].[tbl_products_parents] CHECK CONSTRAINT [FK_tbl_products_parents_tbl_categories]";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_products_parents]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
                            ALTER TABLE [dbo].[tbl_product]  WITH CHECK ADD  CONSTRAINT [FK_tbl_product_tbl_products_parents] FOREIGN KEY([parent_Id])
                            REFERENCES [dbo].[tbl_products_parents] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_products_parents]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
                            ALTER TABLE [dbo].[tbl_product] CHECK CONSTRAINT [FK_tbl_product_tbl_products_parents]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_sizes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
                           ALTER TABLE [dbo].[tbl_product]  WITH CHECK ADD  CONSTRAINT [FK_tbl_product_tbl_sizes] FOREIGN KEY([size_Id])
                           REFERENCES [dbo].[tbl_sizes] ([Id])
                           
                           IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_sizes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
                           ALTER TABLE [dbo].[tbl_product] CHECK CONSTRAINT [FK_tbl_product_tbl_sizes]";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'Is_Additions'
                                 )
                                 begin
								 alter table tbl_categories
                                 add Is_Additions bit  null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'RelatedTransactionId'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add RelatedTransactionId nvarchar(50)  null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            try
            {
                commandText = @"update A set A.UnitId=P.UnitId FROM   tbl_sale_bill_transactions A INNER JOIN
                            tbl_product P 		ON A.Product_Id=P.Id where A.UnitId is null";
                ExcuteNonQuery(Con, commandText);
            }
            catch { }
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'CountIsSessionNotTimes'
                                 )
                                 begin
								 alter table tbl_branches
                                 add CountIsSessionNotTimes bit null default (1) ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'PurchasePrice'
                                 )
                                 begin
								 alter table tbl_product
                                 add PurchasePrice decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_component]')
                                          AND name = 'PurchasePrice'
                                 )
                                 begin
								 alter table tbl_component
                                 add PurchasePrice decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_component]')
                                          AND name = 'PurchasePrice'
                                 )
                                 begin
								 alter table tbl_component
                                 add PurchasePrice decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'UnitCost'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add UnitCost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'TotalCost'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add TotalCost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"ALTER VIEW [dbo].[View_SoldItems]
AS
SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PriceList, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.Quantity * - 1 ELSE dbo.tbl_sale_bill_transactions.Quantity END AS Quantity, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.TotalPrice * - 1 ELSE dbo.tbl_sale_bill_transactions.TotalPrice END AS TotalPrice, dbo.tbl_SaleBills.Count, dbo.tbl_SaleBills.Client_Id, dbo.tbl_SaleBills.type, 
                         dbo.tbl_SaleBills.is_refund, dbo.tbl_SaleBills.Session_Id, dbo.tbl_SaleBills.User_Id, dbo.tbl_SaleBills.SalaCaptinId, dbo.tbl_SaleBills.DeliveryManId, dbo.tbl_SaleBills.BranchId, dbo.tbl_SaleBills.IsDeleted, 
                         dbo.tbl_SaleBills.TableId, dbo.tbl_SaleBills.DailyCount, dbo.tbl_SaleBills.YearCount, dbo.tbl_SaleBills.Is_Cash, dbo.tbl_SaleBills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS SoldUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit, dbo.tbl_sale_bill_transactions.TotalCost, 
                         dbo.tbl_sale_bill_transactions.UnitCost, dbo.tbl_categories.MenuId
FROM            dbo.tbl_product INNER JOIN
                         dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                         dbo.tbl_sale_bill_transactions ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id INNER JOIN
                         dbo.tbl_SaleBills ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id INNER JOIN
                         dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                         dbo.tbl_units AS tbl_units_1 ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id
WHERE        (dbo.tbl_SaleBills.IsDeleted <> 1) OR
                         (dbo.tbl_SaleBills.IsDeleted IS NULL)";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroup]')
                                          AND name = 'KitchenScreenIndex'
                                 )
                                 begin
								 alter table tbl_CategoriesGroup
                                 add KitchenScreenIndex int null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"					 alter table tbl_inventory_details
                                 alter column current_balance decimal null;
                               ";
            ExcuteNonQuery(Con, commandText);
            commandText = @" alter table tbl_inventory_details
                                 alter column real_balance decimal null;

                                alter table tbl_inventory_details
                                 alter column increase decimal null;

								  alter table tbl_inventory_details
                                 alter column decrease decimal null;";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CollectedFromDeliver'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CollectedFromDeliver bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = "update tbl_SaleBills set CollectedFromDeliver =0 where CollectedFromDeliver is null";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'KitchenDone'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add KitchenDone bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'PointsCount'
                                 )
                                 begin
								 alter table tbl_product
                                 add PointsCount int null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'PointsActive'
                                 )
                                 begin
								 alter table tbl_branches
                                 add PointsActive bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"update tbl_product set PointsCount=0 where PointsCount is null";
            ExcuteNonQuery(Con, commandText);

            commandText = @" if Not Exists ( Select * from Permissions where Id='200')
                             begin
                               insert into Permissions(Id,Name,GroupId) values ('200',N'عرض احصائيات الشاشة الرئيسية',4)
                             end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_component]')
                                          AND name = 'MinQuantity'
                                 )
                                 begin
								 alter table tbl_component
                                 add MinQuantity decimal(18, 2) null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'MinQuantity'
                                 )
                                 begin
								 alter table tbl_product
                                 add MinQuantity decimal(18, 2) null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'CaptinOrderNotRecieveBoon'
                                 )
                                 begin
								 alter table tbl_branches
                                 add CaptinOrderNotRecieveBoon bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Tables]')
                                          AND name = 'Name'
                                 )
                                 begin
								 alter table tbl_Tables
                                 add Name nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TablesCategories]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[TablesCategories](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
	[IsAvailable] [bit] NULL,
	[BranchId] [int] NULL,
 CONSTRAINT [PK_TablesCategories] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TablesCategories_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[TablesCategories]'))
ALTER TABLE [dbo].[TablesCategories]  WITH CHECK ADD  CONSTRAINT [FK_TablesCategories_tbl_branches] FOREIGN KEY([BranchId])
REFERENCES [dbo].[tbl_branches] ([Id])";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TablesCategories_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[TablesCategories]'))
ALTER TABLE [dbo].[TablesCategories] CHECK CONSTRAINT [FK_TablesCategories_tbl_branches]
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Tables]')
                                          AND name = 'TableCategoryId'
                                 )
                                 begin
								 alter table tbl_Tables
                                 add TableCategoryId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Tables_TablesCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Tables]'))
ALTER TABLE [dbo].[tbl_Tables]  WITH CHECK ADD  CONSTRAINT [FK_tbl_Tables_TablesCategories] FOREIGN KEY([TableCategoryId])
REFERENCES [dbo].[TablesCategories] ([Id])";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Tables_TablesCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Tables]'))
ALTER TABLE [dbo].[tbl_Tables] CHECK CONSTRAINT [FK_tbl_Tables_TablesCategories]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * From TablesCategories)
BEGIN
if Exists(select * from tbl_Tables)
begin
insert into TablesCategories(Id,No,IsAvailable,Name,BranchId)
select Top  1 cast (Id as nvarchar(50)) as Id,Id as No,1 as IsAvailable,N'الصالة الرئيسية' as Name,Id as BranchId  from tbl_branches

update tbl_Tables set TableCategoryId=(select top 1 Id from TablesCategories)
end
End";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'BackupPath'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add BackupPath nvarchar(MAX) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_users]')
                                          AND name = 'CommandsPassword'
                                 )
                                 begin
								 alter table tbl_users
                                 add CommandsPassword nvarchar(max) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'IsDeleted'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add IsDeleted bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER VIEW [dbo].[View_SoldItems]
AS
SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PriceList, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.Quantity * - 1 ELSE dbo.tbl_sale_bill_transactions.Quantity END AS Quantity, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.TotalPrice * - 1 ELSE dbo.tbl_sale_bill_transactions.TotalPrice END AS TotalPrice, dbo.tbl_SaleBills.Count, dbo.tbl_SaleBills.Client_Id, dbo.tbl_SaleBills.type, 
                         dbo.tbl_SaleBills.is_refund, dbo.tbl_SaleBills.Session_Id, dbo.tbl_SaleBills.User_Id, dbo.tbl_SaleBills.SalaCaptinId, dbo.tbl_SaleBills.DeliveryManId, dbo.tbl_SaleBills.BranchId, dbo.tbl_SaleBills.IsDeleted, 
                         dbo.tbl_SaleBills.TableId, dbo.tbl_SaleBills.DailyCount, dbo.tbl_SaleBills.YearCount, dbo.tbl_SaleBills.Is_Cash, dbo.tbl_SaleBills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS SoldUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit, dbo.tbl_sale_bill_transactions.TotalCost, 
                         dbo.tbl_sale_bill_transactions.UnitCost, dbo.tbl_categories.MenuId
FROM            dbo.tbl_product INNER JOIN
                         dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                         dbo.tbl_sale_bill_transactions ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id INNER JOIN
                         dbo.tbl_SaleBills ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id INNER JOIN
                         dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                         dbo.tbl_units AS tbl_units_1 ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id
WHERE        (dbo.tbl_SaleBills.IsDeleted <> 1 OR dbo.tbl_SaleBills.IsDeleted IS NULL) AND (dbo.tbl_sale_bill_transactions.IsDeleted <> 1 OR dbo.tbl_sale_bill_transactions.IsDeleted IS NULL)";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_ComponentCategories]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_ComponentCategories](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[No] [int] NULL,
                            	[Name] [nvarchar](50) NOT NULL,
                            	[Description] [nvarchar](max) NULL,
                            	[ImagePath] [nvarchar](max) NULL,
                            	[IsDeleted] [bit] NULL,
                             CONSTRAINT [PK_tbl_ComponentCategories] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_component]')
                                          AND name = 'CategoryId'
                                 )
                                 begin
								 alter table tbl_component
                                 add CategoryId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_component_tbl_ComponentCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_component]'))
                            ALTER TABLE [dbo].[tbl_component]  WITH CHECK ADD  CONSTRAINT [FK_tbl_component_tbl_ComponentCategories] FOREIGN KEY([CategoryId])
                            REFERENCES [dbo].[tbl_ComponentCategories] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_component_tbl_ComponentCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_component]'))
                            ALTER TABLE [dbo].[tbl_component] CHECK CONSTRAINT [FK_tbl_component_tbl_ComponentCategories]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'SaleByStoreBalance'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add SaleByStoreBalance bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]')
                                          AND name = 'Cost'
                                 )
                                 begin
								 alter table tbl_manufactoring_used_components
                                 add Cost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]')
                                          AND name = 'TotalCost'
                                 )
                                 begin
								 alter table tbl_manufactoring_used_components
                                 add TotalCost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]')
                                          AND name = 'Cost'
                                 )
                                 begin
								 alter table tbl_manufactoring_produced_components
                                 add Cost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]')
                                          AND name = 'TotalCost'
                                 )
                                 begin
								 alter table tbl_manufactoring_produced_components
                                 add TotalCost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'UseBillTypeInDailyCounts'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add UseBillTypeInDailyCounts bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @" if Not Exists ( Select * from Permissions where Id='201')
                             begin
                               insert into Permissions(Id,Name,GroupId) values ('201',N'عرض طباعه تفاصيل اليومية',4)
                             end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]')
                                          AND name = 'Difference'
                                 )
                                 begin
								 alter table tbl_casher_sessions
                                 add Difference decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'Description'
                                 )
                                 begin
								 alter table tbl_product
                                 add Description nvarchar(500) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeConstraints]') AND type in (N'U'))
                                BEGIN
                                CREATE TABLE [dbo].[tbl_MoneySafeConstraints](
                                	[Id] [int] NOT NULL,
                                	[Name] [nvarchar](50) NULL,
                                	[InsertDate] [datetime] NULL,
                                	[LastModifiedDate] [datetime] NULL,
                                	[IsDeleted] [bit] NULL,
                                 CONSTRAINT [PK_tbl_MoneySafeConstraints] PRIMARY KEY CLUSTERED 
                                (
                                	[Id] ASC
                                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY]
                                END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]') AND type in (N'U'))
                                BEGIN
                                CREATE TABLE [dbo].[tbl_MoneySafes](
                                	[Id] [nvarchar](50) NOT NULL,
                                	[BranchId] [int] NOT NULL,
                                	[Name] [nvarchar](50) NULL,
                                	[OpenBalance] [decimal](18, 2) NULL,
                                	[InsertDate] [datetime] NULL,
                                	[LastModifiedDate] [datetime] NULL,
                                	[IsDeleted] [bit] NULL,
                                 CONSTRAINT [PK_tbl_money_safes] PRIMARY KEY CLUSTERED 
                                (
                                	[Id] ASC
                                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY]
                                END
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
                                ALTER TABLE [dbo].[tbl_MoneySafes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafes_tbl_branches] FOREIGN KEY([BranchId])
                                REFERENCES [dbo].[tbl_branches] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
                                ALTER TABLE [dbo].[tbl_MoneySafes] CHECK CONSTRAINT [FK_tbl_MoneySafes_tbl_branches]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]') AND type in (N'U'))
                                BEGIN
                                CREATE TABLE [dbo].[tbl_MoneySafeTrxs](
                                	[Id] [nvarchar](50) NOT NULL,
                                	[No] [int] NOT NULL,
                                	[Notes] [nvarchar](250) NULL,
                                	[Date] [datetime] NOT NULL,
                                	[MoneyIn] [decimal](18, 2) NULL,
                                	[MoneyOut] [decimal](18, 2) NULL,
                                	[ConstraintId] [int] NOT NULL,
                                	[SafeId] [nvarchar](50) NULL,
                                	[CasherMachineId] [int] NULL,
                                	[SessionId] [nvarchar](50) NULL,
                                	[InsertDate] [datetime] NULL,
                                	[LastModifiedDate] [datetime] NULL,
                                	[IsDeleted] [bit] NULL,
                                	[BillId] [nvarchar](50) NULL,
                                 CONSTRAINT [PK_tbl_MoneySafeTrxs] PRIMARY KEY CLUSTERED 
                                (
                                	[Id] ASC
                                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY]
                                END
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
                                ALTER TABLE [dbo].[tbl_MoneySafes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafes_tbl_branches] FOREIGN KEY([BranchId])
                                REFERENCES [dbo].[tbl_branches] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
                                ALTER TABLE [dbo].[tbl_MoneySafes] CHECK CONSTRAINT [FK_tbl_MoneySafes_tbl_branches]
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_casher_sessions] FOREIGN KEY([SessionId])
                                REFERENCES [dbo].[tbl_casher_sessions] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_casher_sessions]
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_cashier_machines] FOREIGN KEY([CasherMachineId])
                                REFERENCES [dbo].[tbl_cashier_machines] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_cashier_machines]
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints] FOREIGN KEY([ConstraintId])
                                REFERENCES [dbo].[tbl_MoneySafeConstraints] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafes] FOREIGN KEY([SafeId])
                                REFERENCES [dbo].[tbl_MoneySafes] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafes]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_box_inout]')
                                          AND name = 'SafeTrxID'
                                 )
                                 begin
								 alter table tbl_box_inout
                                 add SafeTrxID nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'SalaryTypeId'
                                 )
                                 begin
								 alter table tbl_salary
                                 add SalaryTypeId int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'StandardValue'
                                 )
                                 begin
								 alter table tbl_salary
                                 add StandardValue decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'ExtraValue'
                                 )
                                 begin
								 alter table tbl_salary
                                 add ExtraValue decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'DiscountValue'
                                 )
                                 begin
								 alter table tbl_salary
                                 add DiscountValue decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'NetSalary'
                                 )
                                 begin
								 alter table tbl_salary
                                 add NetSalary decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'Month'
                                 )
                                 begin
								 alter table tbl_salary
                                 add Month int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'Year'
                                 )
                                 begin
								 alter table tbl_salary
                                 add Year int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'DueDate'
                                 )
                                 begin
								 alter table tbl_salary
                                 add DueDate datetime null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_attendance]')
                                          AND name = 'IsLeaveInNextDay'
                                 )
                                 begin
								 alter table tbl_attendance
                                 add IsLeaveInNextDay bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_employees]')
                                          AND name = 'WorkHoursPerDay'
                                 )
                                 begin
								 alter table tbl_employees
                                 add WorkHoursPerDay int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SalaCaptain]')
                                          AND name = 'RelatedSalaId'
                                 )
                                 begin
								 alter table tbl_SalaCaptain    
                                 add RelatedSalaId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'SalesBySession'
                                 )
                                 begin
								 alter table tbl_branches    
                                 add SalesBySession bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"Alter VIEW [dbo].[View_SoldItems]
AS
SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PriceList, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.Quantity * - 1 ELSE dbo.tbl_sale_bill_transactions.Quantity END AS Quantity, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.TotalPrice * - 1 ELSE dbo.tbl_sale_bill_transactions.TotalPrice END AS TotalPrice, dbo.tbl_SaleBills.Count, dbo.tbl_SaleBills.Client_Id, dbo.tbl_SaleBills.type, 
                         dbo.tbl_SaleBills.is_refund, dbo.tbl_SaleBills.Session_Id, dbo.tbl_SaleBills.User_Id, dbo.tbl_SaleBills.SalaCaptinId, dbo.tbl_SaleBills.DeliveryManId, dbo.tbl_SaleBills.BranchId, dbo.tbl_SaleBills.IsDeleted, 
                         dbo.tbl_SaleBills.TableId, dbo.tbl_SaleBills.DailyCount, dbo.tbl_SaleBills.YearCount, dbo.tbl_SaleBills.Is_Cash, dbo.tbl_SaleBills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS SoldUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit, dbo.tbl_sale_bill_transactions.TotalCost, 
                         dbo.tbl_sale_bill_transactions.UnitCost, dbo.tbl_categories.MenuId, dbo.tbl_SaleBills.IsDone, dbo.tbl_sale_bill_transactions.DiscountValue, dbo.tbl_casher_sessions.DateFrom AS StartSession
FROM            dbo.tbl_product LEFT JOIN
                         dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                         dbo.tbl_sale_bill_transactions ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id INNER JOIN
                         dbo.tbl_SaleBills ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id INNER JOIN
                         dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                         dbo.tbl_units AS tbl_units_1 ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id INNER JOIN
                         dbo.tbl_casher_sessions ON dbo.tbl_SaleBills.Session_Id = dbo.tbl_casher_sessions.Id
WHERE        (dbo.tbl_SaleBills.IsDeleted <> 1 OR
                         dbo.tbl_SaleBills.IsDeleted IS NULL) AND (dbo.tbl_sale_bill_transactions.IsDeleted <> 1 OR
                         dbo.tbl_sale_bill_transactions.IsDeleted IS NULL)";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'VisaPaid'
                                 )
                                 begin
								 alter table tbl_SaleBills    
                                 add VisaPaid decimal(18,3) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
                                          AND name = 'TransactionId'
                                 )
                                 begin
								 alter table tbl_stock_permissions_info    
                                 add TransactionId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Additions]') AND type in (N'U'))
                           BEGIN
                           CREATE TABLE [dbo].[Additions](
                           	[Id] [nvarchar](50) NOT NULL,
                           	[No] [int] NULL,
                           	[Name] [nvarchar](100) NULL,
                           	[Price] [decimal](18, 2) NULL,
                           	[ParentId] [nvarchar](50) NULL,
                           	[IsDeleted] [bit] NULL,
                            CONSTRAINT [PK_Additions] PRIMARY KEY CLUSTERED 
                           (
                           	[Id] ASC
                           )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                           ) ON [PRIMARY]
                           END
                           
                           IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Additions_Additions]') AND parent_object_id = OBJECT_ID(N'[dbo].[Additions]'))
                           ALTER TABLE [dbo].[Additions]  WITH CHECK ADD  CONSTRAINT [FK_Additions_Additions] FOREIGN KEY([Id])
                           REFERENCES [dbo].[Additions] ([Id])
                           
                           IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Additions_Additions]') AND parent_object_id = OBJECT_ID(N'[dbo].[Additions]'))
                           ALTER TABLE [dbo].[Additions] CHECK CONSTRAINT [FK_Additions_Additions]
                           ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductAdditions]') AND type in (N'U'))
                           BEGIN
                           CREATE TABLE [dbo].[ProductAdditions](
                           	[Id] [nvarchar](50) NOT NULL,
                           	[ProductId] [nvarchar](50) NULL,
                           	[AdditionId] [nvarchar](50) NULL,
                           	[IsDeleted] [bit] NULL,
                            CONSTRAINT [PK_ProductAdditions] PRIMARY KEY CLUSTERED 
                           (
                           	[Id] ASC
                           )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                           ) ON [PRIMARY]
                           END
                           
                                                     
                           IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                           ALTER TABLE [dbo].[ProductAdditions]  WITH CHECK ADD  CONSTRAINT [FK_ProductAdditions_tbl_product] FOREIGN KEY([ProductId])
                           REFERENCES [dbo].[tbl_product] ([Id])
                           
                           IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                           ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_tbl_product]
                           ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                   SELECT*
                                   FROM   sys.columns
                                   WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                            AND name = 'IsAddition'
                                   )
                                   begin
			  					 alter table tbl_product    
                                   add IsAddition bit null default(0);
                                   end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                   SELECT*
                                   FROM   sys.columns
                                   WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                            AND name = 'AdditionParentId'
                                   )
                                   begin
			  					 alter table tbl_product    
                                   add AdditionParentId nvarchar(50) null;
                                   end";
            ExcuteNonQuery(Con, commandText);



            commandText = @"IF NOT EXISTS (
                                   SELECT*
                                   FROM   sys.columns
                                   WHERE  object_id = OBJECT_ID(N'[dbo].[ProductAdditions]')
                                            AND name = 'ProductAdditionId'
                                   )
                                   begin
			  					 alter table ProductAdditions    
                                   add ProductAdditionId nvarchar(50) null;
                                   end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_productAddition]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                            ALTER TABLE [dbo].[ProductAdditions]  WITH CHECK ADD  CONSTRAINT [FK_ProductAdditions_tbl_productAddition] FOREIGN KEY([ProductAdditionId])
                            REFERENCES [dbo].[tbl_product] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_productAddition]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                            ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_tbl_productAddition]

 
                           IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_Additions]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                           ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_Additions]

                           IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_Additions1]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                           ALTER TABLE [dbo].[ProductAdditions]  WITH CHECK ADD  CONSTRAINT [FK_ProductAdditions_Additions1] FOREIGN KEY([AdditionId])
                           REFERENCES [dbo].[tbl_product] ([Id])
                            ";
            ExcuteNonQuery(Con, commandText);

         

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]')
                                          AND name = 'Price'
                                 )
                                 begin
								 alter table tbl_employees_consumption_details
                                 add Price decimal(18,2) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'PersonsCount'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add PersonsCount int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'TableTime'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add TableTime nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Rooms]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Rooms](
	[Id] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](100) NULL,
	[IsDeleted] [bit] NULL,
	[BranchId] [int] NOT NULL,
 CONSTRAINT [PK_Rooms] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

                                                                                                    
                           ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RoomDevices]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[RoomDevices](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[Name] [nvarchar](50) NULL,
                            	[RoomId] [nvarchar](50) NOT NULL,
                            	[IsDeleted] [bit] NULL,
                            	[BranchId] [int] NOT NULL,
                             CONSTRAINT [PK_RoomDevices] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_RoomDevices_Rooms]') AND parent_object_id = OBJECT_ID(N'[dbo].[RoomDevices]'))
                            ALTER TABLE [dbo].[RoomDevices]  WITH CHECK ADD  CONSTRAINT [FK_RoomDevices_Rooms] FOREIGN KEY([RoomId])
                            REFERENCES [dbo].[Rooms] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_RoomDevices_Rooms]') AND parent_object_id = OBJECT_ID(N'[dbo].[RoomDevices]'))
                            ALTER TABLE [dbo].[RoomDevices] CHECK CONSTRAINT [FK_RoomDevices_Rooms]

                                                                                                    
                           ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'RoomId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add RoomId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[Rooms]')
                                          AND name = 'No'
                                 )
                                 begin
								 alter table Rooms
                                 add No int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[RoomDevices]')
                                          AND name = 'No'
                                 )
                                 begin
								 alter table RoomDevices
                                 add No int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'DeviceId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add DeviceId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_RoomDevices]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH CHECK ADD  CONSTRAINT [FK_tbl_SaleBills_RoomDevices] FOREIGN KEY([DeviceId])
REFERENCES [dbo].[RoomDevices] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_RoomDevices]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_RoomDevices]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Company]')
                                          AND name = 'EMenuUserId'
                                 )
                                 begin
								 alter table tbl_Company
                                 add EMenuUserId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Company]')
                                          AND name = 'EMenuId'
                                 )
                                 begin
								 alter table tbl_Company
                                 add EMenuId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[ItemsMenus]')
                                          AND name = 'EMenuMainCategoryId'
                                 )
                                 begin
								 alter table ItemsMenus
                                 add EMenuMainCategoryId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'EMenuSubCategoryId'
                                 )
                                 begin
								 alter table tbl_categories
                                 add EMenuSubCategoryId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'EMenuProductId'
                                 )
                                 begin
								 alter table tbl_product
                                 add EMenuProductId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]')
                                          AND name = 'EMenuProductId'
                                 )
                                 begin
								 alter table tbl_products_parents
                                 add EMenuProductId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'EMenuBillId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add EMenuBillId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'EMenuTransactionId'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add EMenuTransactionId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

           

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[View_PurchaseItems]'))
                            EXEC dbo.sp_executesql @statement = N'CREATE VIEW [dbo].[View_PurchaseItems]
                            AS
                            SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PurchasePrice, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                         CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.Quantity * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.Quantity END AS Quantity, 
                         CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.TotalPrice * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.TotalPrice END AS TotalPrice, dbo.tbl_purchase_bills.ExternalBillNo, dbo.tbl_purchase_bills.Client_Id,
                         dbo.tbl_purchase_bills.Is_Refund, dbo.tbl_purchase_bills.Session_Id, dbo.tbl_purchase_bills.casher_Id,  dbo.tbl_purchase_bills.Branch_Id, dbo.tbl_purchase_bills.IsDeleted AS DeletedPurchaseBills, 
                         dbo.tbl_purchase_bills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS PurchaseUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForPurchaseUnit,
                         dbo.tbl_Purchase_Bill_Transactions.UnitPrice, dbo.tbl_categories.MenuId, dbo.tbl_purchase_bills.IsDeleted,  dbo.tbl_Purchase_Bill_Transactions.DiscountValue, dbo.tbl_casher_sessions.DateFrom AS StartSession
                         FROM            dbo.tbl_product INNER JOIN
                                                  dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                                                  dbo.tbl_Purchase_Bill_Transactions ON dbo.tbl_product.Id = dbo.tbl_Purchase_Bill_Transactions.ItemId INNER JOIN
                                                  dbo.tbl_purchase_bills ON dbo.tbl_Purchase_Bill_Transactions.Bill_Id = dbo.tbl_purchase_bills.Id INNER JOIN
                                                  dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                                                  dbo.tbl_units AS tbl_units_1 ON dbo.tbl_Purchase_Bill_Transactions.UnitId = tbl_units_1.Id INNER JOIN
                                                  dbo.tbl_casher_sessions ON dbo.tbl_purchase_bills.Session_Id = dbo.tbl_casher_sessions.Id
                         WHERE        (dbo.tbl_purchase_bills.IsDeleted <> 1 OR
                         dbo.tbl_purchase_bills.IsDeleted IS NULL) '";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[View_PurchasedComponets]'))
                            EXEC dbo.sp_executesql @statement = N'CREATE VIEW [dbo].[View_PurchasedComponets]
                            AS
                              SELECT        dbo.tbl_component.Id, dbo.tbl_component.No, dbo.tbl_component.Barcode, dbo.tbl_component.Name, dbo.tbl_component.PurchasePrice, dbo.tbl_component.CategoryId, dbo.tbl_ComponentCategories.Name AS CategoryName, 
                         CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.Quantity * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.Quantity END AS Quantity, 
                         CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.TotalPrice * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.TotalPrice END AS TotalPrice, dbo.tbl_purchase_bills.ExternalBillNo, dbo.tbl_purchase_bills.Client_Id,
                         dbo.tbl_purchase_bills.Is_Refund, dbo.tbl_purchase_bills.Session_Id, dbo.tbl_purchase_bills.casher_Id,  dbo.tbl_purchase_bills.Branch_Id, dbo.tbl_purchase_bills.IsDeleted AS IsDeletedComponentsBills, 
                         dbo.tbl_purchase_bills.Date, dbo.tbl_component.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS PurchaseUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForPurchaseUnit, 
                         dbo.tbl_Purchase_Bill_Transactions.UnitPrice,  dbo.tbl_Purchase_Bill_Transactions.DiscountValue, dbo.tbl_casher_sessions.DateFrom AS StartSession
                         FROM            dbo.tbl_component INNER JOIN
                                                  dbo.tbl_ComponentCategories ON dbo.tbl_component.CategoryId = dbo.tbl_ComponentCategories.Id INNER JOIN
                                                  dbo.tbl_Purchase_Bill_Transactions ON dbo.tbl_component.Id = dbo.tbl_Purchase_Bill_Transactions.Component_Id INNER JOIN
                                                  dbo.tbl_purchase_bills ON dbo.tbl_Purchase_Bill_Transactions.Bill_Id = dbo.tbl_purchase_bills.Id INNER JOIN
                                                  dbo.tbl_units ON dbo.tbl_component.UnitId = dbo.tbl_units.Id INNER JOIN
                                                  dbo.tbl_units AS tbl_units_1 ON dbo.tbl_Purchase_Bill_Transactions.UnitId = tbl_units_1.Id INNER JOIN
                                                  dbo.tbl_casher_sessions ON dbo.tbl_purchase_bills.Session_Id = dbo.tbl_casher_sessions.Id
                         WHERE        (dbo.tbl_purchase_bills.IsDeleted <> 1 OR
                         dbo.tbl_purchase_bills.IsDeleted IS NULL)  '";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TempSaleBills]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[TempSaleBills](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[Date] [datetime] NOT NULL,
                            	[Count] [int] NOT NULL,
                            	[Client_Id] [nvarchar](50) NULL,
                            	[Client_Name] [nvarchar](50) NULL,
                            	[Client_Address] [nvarchar](max) NULL,
                            	[Client_Phone] [nvarchar](50) NULL,
                            	[User_Id] [nvarchar](50) NULL,
                            	[type] [nvarchar](50) NULL,
                            	[IsDeleted] [bit] NULL,
                            	[BranchId] [int] NULL,
                            	[Total] [decimal](18, 2) NULL,
                            	[DiscountPercent] [decimal](18, 2) NULL,
                            	[DiscountValue] [decimal](18, 2) NULL,
                            	[TotalAfterDiscount] [decimal](18, 2) NULL,
                            	[Service] [decimal](18, 2) NULL,
                            	[TotalAfterService] [decimal](18, 2) NULL,
                            	[VatPercent] [decimal](18, 2) NULL,
                            	[VatValue] [decimal](18, 2) NULL,
                            	[TotalAfterVat] [decimal](18, 2) NULL,
                            	[ChargingCost] [decimal](18, 2) NULL,
                            	[FinalValue] [decimal](18, 2) NULL,
                            	[IsAccepted] [bit] NULL,
                            	[BillId] [nvarchar](50) NULL,
                             CONSTRAINT [PK_TempSaleBills] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_admin]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_admin](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[UserId] [nvarchar](max) NOT NULL,
                            	[InsertDate] [datetime] NULL,
                            	[LastModifiedDate] [datetime] NULL,
                            	[IsDeleted] [bit] NULL,
                             CONSTRAINT [PK_tbl_admin] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END
                            ";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TempTransactions]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[TempTransactions](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[tempsale_bill_Id] [nvarchar](50) NOT NULL,
                            	[Product_Id] [nvarchar](50) NULL,
                            	[Name] [nvarchar](90) NULL,
                            	[No] [int] NULL,
                            	[ComponentId] [nvarchar](50) NULL,
                            	[UnitPrice] [decimal](18, 2) NULL,
                            	[TotalBeforeDiscont] [decimal](18, 2) NULL,
                            	[DiscountPercent] [decimal](18, 2) NULL,
                            	[DiscountValue] [decimal](18, 2) NULL,
                            	[TotalPrice] [decimal](18, 2) NULL,
                            	[Quantity] [decimal](18, 3) NULL,
                            	[UnitId] [nvarchar](50) NULL,
                            	[Notes] [nvarchar](max) NULL,
                            	[RelatedTransactionId] [nvarchar](50) NULL,
                            	[UnitCost] [decimal](18, 2) NULL,
                            	[TotalCost] [decimal](18, 2) NULL,
                            	[IsDeleted] [bit] NULL,
                             CONSTRAINT [PK_TempTransactions] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
                            ALTER TABLE [dbo].[TempSaleBills]  WITH CHECK ADD  CONSTRAINT [FK_TempSaleBills_tbl_clients] FOREIGN KEY([Client_Id])
                            REFERENCES [dbo].[tbl_clients] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
                            ALTER TABLE [dbo].[TempSaleBills] CHECK CONSTRAINT [FK_TempSaleBills_tbl_clients]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
                            ALTER TABLE [dbo].[TempSaleBills]  WITH CHECK ADD  CONSTRAINT [FK_TempSaleBills_tbl_users] FOREIGN KEY([User_Id])
                            REFERENCES [dbo].[tbl_users] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
                            ALTER TABLE [dbo].[TempSaleBills] CHECK CONSTRAINT [FK_TempSaleBills_tbl_users]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions]  WITH CHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_component] FOREIGN KEY([ComponentId])
                            REFERENCES [dbo].[tbl_component] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_component]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions]  WITH CHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_product] FOREIGN KEY([Product_Id])
                            REFERENCES [dbo].[tbl_product] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_product]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions]  WITH CHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_units] FOREIGN KEY([UnitId])
                            REFERENCES [dbo].[tbl_units] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_units]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_TempSaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions]  WITH CHECK ADD  CONSTRAINT [FK_TempTransactions_TempSaleBills] FOREIGN KEY([tempsale_bill_Id])
                            REFERENCES [dbo].[TempSaleBills] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_TempSaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_TempSaleBills]";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'paymentTypeId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add paymentTypeId int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'RestPaid'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add RestPaid decimal(18,3) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"alter table tbl_users alter column user_password nvarchar(max) null";
            ExcuteNonQuery(Con, commandText);

            commandText = @"update tbl_SaleBills set CashPaid = FinalValue Where CashPaid = 0 and Client_Name = N'' and is_refund = 1
                            update tbl_SaleBills set paymentTypeId = 1 Where FinalValue = CashPaid and paymentTypeId is null
                            update tbl_SaleBills set paymentTypeId = 1 Where FinalValue <> CashPaid and paymentTypeId is null
                            update tbl_SaleBills set VisaPaid = 0 where VisaPaid is NULL
                            update tbl_SaleBills set RestPaid = 0 where FinalValue = (CashPaid + VisaPaid) and RestPaid is null
                            update tbl_SaleBills set RestPaid = FinalValue - (CashPaid + VisaPaid) where FinalValue <> (CashPaid + VisaPaid) and RestPaid is null";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'IsTimeStop'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add IsTimeStop bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'AddedDate'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add AddedDate datetime null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'PartsCount'
                                 )
                                 begin
								 alter table tbl_product
                                 add PartsCount int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'SpicyNormalPopUp'
                                 )
                                 begin
								 alter table tbl_product
                                 add SpicyNormalPopUp bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sizes]')
                                          AND name = 'OrderNo'
                                 )
                                 begin
								 alter table tbl_sizes
                                 add OrderNo int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  NOT EXISTS (SELECT * FROM sys.objects 
                            WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryAreaCosts]') AND type in (N'U'))
                            Begin
							CREATE TABLE [dbo].[DeliveryAreaCosts](
								[Id] [nvarchar](50) NOT NULL,
								[No] [int] NULL,
								[AreaName] [nvarchar](max) NOT NULL,
								[DeliveryCost] [decimal](18, 2) NULL,
                                [InsertDate] [datetime] NULL,
                                [LastModifiedDate] [datetime] NULL,
                                [IsDeleted] [bit] NULL,
							 CONSTRAINT [PK_DeliveryAreaCosts] PRIMARY KEY CLUSTERED 
							(
								[Id] ASC
							)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
							) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
							end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'DeliveryAreaCostId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add DeliveryAreaCostId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientAddresses]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[ClientAddresses](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[ClientId] [nvarchar](50) NOT NULL,
                            	[Address] [nvarchar](max) NULL,
                            	[IsDeleted] [bit] NULL,
                            	[InsertDate] [datetime] NULL,
                            	[LastModifiedDate] [datetime] NULL,
                             CONSTRAINT [PK_ClientAddresses] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientPhones]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[ClientPhones](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[ClientId] [nvarchar](50) NOT NULL,
                            	[PhoneNo] [nvarchar](50) NULL,
                            	[IsDeleted] [bit] NULL,
                            	[InsertDate] [datetime] NULL,
                            	[LastModifiedDate] [datetime] NULL,
                             CONSTRAINT [PK_ClientPhones] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientAddresses_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientAddresses]'))
                            ALTER TABLE [dbo].[ClientAddresses]  WITH CHECK ADD  CONSTRAINT [FK_ClientAddresses_tbl_clients] FOREIGN KEY([ClientId])
                            REFERENCES [dbo].[tbl_clients] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientAddresses_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientAddresses]'))
                            ALTER TABLE [dbo].[ClientAddresses] CHECK CONSTRAINT [FK_ClientAddresses_tbl_clients]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientPhones_ClientPhones]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientPhones]'))
                            ALTER TABLE [dbo].[ClientPhones]  WITH CHECK ADD  CONSTRAINT [FK_ClientPhones_ClientPhones] FOREIGN KEY([ClientId])
                            REFERENCES [dbo].[tbl_clients] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientPhones_ClientPhones]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientPhones]'))
                            ALTER TABLE [dbo].[ClientPhones] CHECK CONSTRAINT [FK_ClientPhones_ClientPhones]
                            ";
            ExcuteNonQuery(Con, commandText);


                //commandText = @" IF NOT EXISTS (SELECT * FROM tbl_units 
                //                 WHERE Id = N'123')
                                                
                //                 BEGIN
                //                 INSERT INTO tbl_units
                //                 values (N'123',  N'ساعة', NULL, 1, 0, NULL, 1)
                //                  end";
                //ExcuteNonQuery(Con, commandText);

            commandText = @" IF NOT EXISTS (SELECT * FROM tbl_units WHERE Id = N'123')
BEGIN
    INSERT INTO tbl_units (Id, Name, ParentUnitId, QuantityFromParent, IsDeleted, DeletedDate, IsMainUnit)
    VALUES (N'123', N'ساعة', NULL, 1, 0, NULL, 1)
END";
            ExcuteNonQuery(Con, commandText);





            commandText = @"INSERT INTO ClientPhones (Id, ClientId ,PhoneNo, IsDeleted, InsertDate )
                            SELECT SUBSTRING(Id, 1, 10),Id, client_phone ,Is_Deleted,AddDate  FROM tbl_clients
                            where Id not in (select ClientId from ClientPhones)";
            ExcuteNonQuery(Con, commandText);

            commandText = @" INSERT INTO ClientAddresses(Id, ClientId, Address, IsDeleted, InsertDate)
                            SELECT  'B1-' + SUBSTRING(Id, 1, 12),Id, client_address ,Is_Deleted, AddDate FROM tbl_clients
                            where Id not in (select ClientId from ClientAddresses)";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF  EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_box_inout]')
                                          AND name = 'Side'
                                 )
                                 begin
								 alter table tbl_box_inout
                                 alter column Side  nvarchar(MAX) not null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'WhatsappActive'
                                 )
                                 begin
								 alter table tbl_branches
                                 add WhatsappActive bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'WhatsappNo'
                                 )
                                 begin
								 alter table tbl_branches
                                 add WhatsappNo nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'IsSaleCash'
                                 )
                                 begin
								 alter table tbl_branches
                                 add IsSaleCash bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'Name'
                                 )
                                 begin
								 alter table tbl_product
                                 alter column Name  nvarchar(MAX) not null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'WeightBarcodeUsingTotal'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add WeightBarcodeUsingTotal bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'WeighBalanceStartCode'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add WeighBalanceStartCode nvarchar(50)  null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'DiscountPer'
                                 )
                                 begin
								 alter table tbl_categories
                                 add DiscountPer decimal(18, 2) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'IsNotVisible'
                                 )
                                 begin
								 alter table tbl_product
                                 add IsNotVisible bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'IsKidsArea'
                                 )
                                 begin
								 alter table tbl_branches
                                 add IsKidsArea bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_productsPriceSegment](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[ProductId] [nvarchar](50) NOT NULL,
                            	[UnitId] [nvarchar](50) NOT NULL,
                            	[MinQ] [decimal](18, 2) NOT NULL,
                            	[MaxQ] [decimal](18, 2) NOT NULL,
                            	[Price] [decimal](18, 2) NOT NULL,
                            	[IsDeleted] [bit] NOT NULL,
                             CONSTRAINT [PK_tbl_productsPriceSegment] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
                            ALTER TABLE [dbo].[tbl_productsPriceSegment]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productsPriceSegment_tbl_product] FOREIGN KEY([ProductId])
                            REFERENCES [dbo].[tbl_product] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
                            ALTER TABLE [dbo].[tbl_productsPriceSegment] CHECK CONSTRAINT [FK_tbl_productsPriceSegment_tbl_product]
                            

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
                            ALTER TABLE [dbo].[tbl_productsPriceSegment]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productsPriceSegment_tbl_units] FOREIGN KEY([UnitId])
                            REFERENCES [dbo].[tbl_units] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
                            ALTER TABLE [dbo].[tbl_productsPriceSegment] CHECK CONSTRAINT [FK_tbl_productsPriceSegment_tbl_units]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'Notes'
                                 )
                                 begin
								 alter table tbl_product
                                 add Notes nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'Notes'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add Notes nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            //            commandText = @"IF NOT EXISTS (
            //                                 SELECT*
            //                                 FROM   sys.columns
            //                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
            //                                          AND name = 'UnitId'
            //                                 )
            //                                 begin
            //								 alter table tbl_stock_permissions_info
            //                                 add UnitId nvarchar(50) null;
            //                                 end

            //                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component] FOREIGN KEY([component_Id])
            //REFERENCES [dbo].[tbl_component] ([Id])

            //IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component]

            //IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product] FOREIGN KEY([ItemId])
            //REFERENCES [dbo].[tbl_product] ([Id])

            //IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product]

            //IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_stock_permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions] FOREIGN KEY([stock_permission_id])
            //REFERENCES [dbo].[tbl_stock_permissions] ([id])

            //IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_stock_permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions]

            //IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units] FOREIGN KEY([TrxUnitId])
            //REFERENCES [dbo].[tbl_units] ([Id])

            //IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units]
            //";

            //            ExcuteNonQuery(Con, commandText);

            commandText = @"--------------------------------------------
-- 1️⃣ إضافة العمود TrxUnitId (بدون تكرار)
--------------------------------------------
IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
      AND name = 'TrxUnitId'
)
BEGIN
    -- لو فيه UnitId، نغير اسمه
    IF EXISTS (
        SELECT 1
        FROM sys.columns
        WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
          AND name = 'UnitId'
    )
    BEGIN
        EXEC sp_rename 'dbo.tbl_stock_permissions_info.UnitId', 'TrxUnitId', 'COLUMN';
    END
    ELSE
    BEGIN
        ALTER TABLE [dbo].[tbl_stock_permissions_info]
        ADD [TrxUnitId] NVARCHAR(50) NULL;
    END
END


--------------------------------------------
-- 2️⃣ FK: tbl_stock_permissions_info → tbl_component
--------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_tbl_stock_permissions_info_tbl_component'
      AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
)
BEGIN
    ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  
        CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component] 
        FOREIGN KEY([component_Id])
        REFERENCES [dbo].[tbl_component] ([Id]);
END

ALTER TABLE [dbo].[tbl_stock_permissions_info] 
    CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component];


--------------------------------------------
-- 3️⃣ FK: tbl_stock_permissions_info → tbl_product
--------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_tbl_stock_permissions_info_tbl_product'
      AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
)
BEGIN
    ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  
        CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product] 
        FOREIGN KEY([ItemId])
        REFERENCES [dbo].[tbl_product] ([Id]);
END

ALTER TABLE [dbo].[tbl_stock_permissions_info] 
    CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product];


--------------------------------------------
-- 4️⃣ FK: tbl_stock_permissions_info → tbl_stock_permissions
--------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_tbl_stock_permissions_info_tbl_stock_permissions'
      AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
)
BEGIN
    ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  
        CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions] 
        FOREIGN KEY([stock_permission_id])
        REFERENCES [dbo].[tbl_stock_permissions] ([id]);
END

ALTER TABLE [dbo].[tbl_stock_permissions_info] 
    CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions];


--------------------------------------------
-- 5️⃣ FK: tbl_stock_permissions_info → tbl_units (TrxUnitId)
--------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_tbl_stock_permissions_info_tbl_units'
      AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
)
BEGIN
    ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  
        CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units] 
        FOREIGN KEY([TrxUnitId])
        REFERENCES [dbo].[tbl_units] ([Id]);
END

ALTER TABLE [dbo].[tbl_stock_permissions_info] 
    CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units];
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'InKitchen'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add InKitchen bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]') AND type in (N'U'))
                                    BEGIN
                                    CREATE TABLE [dbo].[ClientsDiscounts](
                                    	[Id] [nvarchar](50) NOT NULL,
                                    	[No] [int] NULL,
                                    	[ClientId] [nvarchar](50) NOT NULL,
                                    	[Date] [datetime] NOT NULL,
                                    	[Notes] [nvarchar](max) NULL,
                                    	[Value] [decimal](18, 2) NOT NULL,
                                    	[SessionId] [nvarchar](50) NOT NULL,
                                    	[BranchId] [int] NOT NULL,
                                    	[UserId] [nvarchar](50) NOT NULL,
                                    	[InsertDate] [datetime] NULL,
                                    	[LastModifiedDate] [datetime] NULL,
                                    	[IsDeleted] [bit] NULL,
                                     CONSTRAINT [PK_ClientsDiscounts] PRIMARY KEY CLUSTERED 
                                    (
                                    	[Id] ASC
                                    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                                    END
                                    
                                    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_branches] FOREIGN KEY([BranchId])
                                    REFERENCES [dbo].[tbl_branches] ([Id])
                                    
                                    IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_branches]
                                    
                                    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_casher_sessions] FOREIGN KEY([SessionId])
                                    REFERENCES [dbo].[tbl_casher_sessions] ([Id])
                                    
                                    IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_casher_sessions]
                                    
                                    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_clients] FOREIGN KEY([ClientId])
                                    REFERENCES [dbo].[tbl_clients] ([Id])
                                    
                                    IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_clients]
                                    
                                    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_users] FOREIGN KEY([UserId])
                                    REFERENCES [dbo].[tbl_users] ([Id])
                                    
                                    IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_users]
                                    
                                    ";
                                    ExcuteNonQuery(Con, commandText);

             commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]')
                                          AND name = 'ClientPaymentId'
                                 )
                                 begin
								 alter table ClientsDiscounts
                                 add ClientPaymentId nvarchar(50) null ;
                                 end

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_client_payments] FOREIGN KEY([ClientPaymentId])
REFERENCES [dbo].[tbl_client_payments] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_client_payments]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'UseSmallTableView'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add UseSmallTableView bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"update tbl_sale_bill_transactions set IsDeleted = 1 where sale_bill_Id in (select Id from tbl_SaleBills where IsDeleted = 1)
update tbl_stock_permissions set IsDeleted = 1  where ConstraintRowId in (select Id from tbl_SaleBills where IsDeleted = 1)
update tbl_stock_permissions_info set IsDeleted = 1 where stock_permission_id in (select Id from tbl_stock_permissions where IsDeleted = 1)";
            ExcuteNonQuery(Con, commandText);

           

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductTypes]') AND type in (N'U'))
                             BEGIN
                             CREATE TABLE [dbo].[ProductTypes](
                             	[Id] [int] NOT NULL,
                             	[Name] [nvarchar](50) NOT NULL,
                              CONSTRAINT [PK_ProductTypes] PRIMARY KEY CLUSTERED 
                             (
                             	[Id] ASC
                             )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                             ) ON [PRIMARY]
                             END
                             
                            
                             
                             ";
            ExcuteNonQuery(Con, commandText);

            commandText = @" IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductTypes] WHERE [Id] = 1)
    INSERT INTO [dbo].[ProductTypes] ([Id], [Name]) VALUES (1, N'صنف');

IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductTypes] WHERE [Id] = 2)
    INSERT INTO [dbo].[ProductTypes] ([Id], [Name]) VALUES (2, N'عرض مكون من اقسام');
                            
                             
                             ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                              SELECT * 
                              FROM INFORMATION_SCHEMA.COLUMNS 
                              WHERE TABLE_NAME = 'tbl_product' 
                                AND COLUMN_NAME = 'TypeId' 
                          )
                          BEGIN
                              ALTER TABLE tbl_product
                              ADD TypeId int null -- أو النوع اللي يناسبك
                          END
                          ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                             SELECT * 
                             FROM INFORMATION_SCHEMA.COLUMNS 
                             WHERE TABLE_NAME = 'tbl_product' 
                               AND COLUMN_NAME = 'IfOfferSupportedCats'
                         )
                         BEGIN
                             ALTER TABLE tbl_product
                             ADD IfOfferSupportedCats nvarchar(max) null -- أو النوع اللي يناسبك
                         END
                         
                          ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                              SELECT * 
                              FROM INFORMATION_SCHEMA.COLUMNS 
                              WHERE TABLE_NAME = 'tbl_Company' 
                                AND COLUMN_NAME = 'DefaultCategoryId'
                          )
                          BEGIN
                              ALTER TABLE tbl_Company
                              ADD DefaultCategoryId nvarchar(50) null -- أو النوع اللي يناسبك
                          END ";
            ExcuteNonQuery(Con, commandText);


            

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'UsingEMenu'
                                 )
                                 begin
								 alter table tbl_branches
                                 add UsingEMenu bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MinimumChargeItemId'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MinimumChargeItemId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MinimumChargePrice1'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MinimumChargePrice1 decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MinimumChargePrice2'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MinimumChargePrice2 decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MinimumChargePrice3'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MinimumChargePrice3 decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            //            commandText = @"IF EXISTS (
            //                                    SELECT*
            //                                    FROM   sys.columns
            //                                    WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
            //                                             AND name = 'UnitId'
            //                                    )
            //                                    begin
            //            EXEC sp_rename 'tbl_stock_permissions_info.UnitId', 'TrxUnitId', 'COLUMN';
            //                                    end";
            //            ExcuteNonQuery(Con, commandText);


            //            commandText = @"
            //IF EXISTS (
            //    SELECT 1
            //    FROM sys.columns
            //    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
            //      AND name = 'UnitId'
            //)
            //    AND NOT EXISTS (
            //        SELECT 1
            //        FROM sys.columns
            //        WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
            //          AND name = 'TrxUnitId'
            //    )
            //    EXEC sp_rename 'dbo.tbl_stock_permissions_info.UnitId', 'TrxUnitId', 'COLUMN'
            //";
            //            ExcuteNonQuery(Con, commandText);

//            commandText = @"IF EXISTS (
//    SELECT 1
//    FROM sys.columns
//    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
//      AND name = 'UnitId'
//)
//AND NOT EXISTS (
//    SELECT 1
//    FROM sys.columns
//    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
//      AND name = 'TrxUnitId'
//)
//BEGIN
//    EXEC sp_rename 'dbo.tbl_stock_permissions_info.UnitId', 'TrxUnitId', 'COLUMN';
//END";
//            ExcuteNonQuery(Con, commandText);

            commandText = @"alter table tbl_manufactoring_used_components alter column Cost decimal(18,4) null
                            alter table tbl_manufactoring_used_components alter column TotalCost decimal(18,4) null
                            
                            alter table tbl_manufactoring_produced_components alter column Cost decimal(18,4) null
                            alter table tbl_manufactoring_produced_components alter column TotalCost decimal(18,4) null
                            
                            alter table tbl_Purchase_Bill_Transactions alter column Quantity decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column UnitPrice decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column TotalBeforeDiscont decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column DiscountPercent decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column DiscountValue decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column TotalPrice decimal(18,4) null";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'SaleStoreId'
                                 )
                                 begin
								 alter table tbl_branches
                                 add SaleStoreId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'PurchaseStoreId'
                                 )
                                 begin
								 alter table tbl_branches
                                 add PurchaseStoreId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'EMenuUsername'
                                 )
                                 begin
								 alter table tbl_branches
                                 add EMenuUsername nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'EMenuPassword'
                                 )
                                 begin
								 alter table tbl_branches
                                 add EMenuPassword nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CarType'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CarType nvarchar(100) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CarColor'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CarColor nvarchar(100) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CarPlateNo'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CarPlateNo nvarchar(100) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'AlwaysShowCategoriesinSaleScreen'
                                 )
                                 begin
								 alter table tbl_branches
                                 add AlwaysShowCategoriesinSaleScreen bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'UseSameProductMultiTimsInSaleBill'
                                 )
                                 begin
								 alter table tbl_branches
                                 add UseSameProductMultiTimsInSaleBill bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_clients]')
                                          AND name = 'SeeYou'
                                 )
                                 begin
								 alter table tbl_clients
                                 add SeeYou bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);


             commandText = @"
DECLARE @tblname NVARCHAR(255);
DECLARE @sql NVARCHAR(MAX);

DECLARE table_cursor CURSOR FOR
SELECT [name] FROM sys.tables WHERE [type] = 'U' ORDER BY [name];

OPEN table_cursor;
FETCH NEXT FROM table_cursor INTO @tblname;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- CreatedDate
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'CreatedDate'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD CreatedDate DATETIME NULL;';
        EXEC sp_executesql @sql;
    END;

    -- LastModifiedDate
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'LastModifiedDate'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD LastModifiedDate DATETIME NULL;';
        EXEC sp_executesql @sql;
    END;

    -- LastActionUserId
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'LastActionUserId'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD LastActionUserId NVARCHAR(50) NULL;';
        EXEC sp_executesql @sql;
    END;

    -- CreatedUserId
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'CreatedUserId'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD CreatedUserId NVARCHAR(50) NULL;';
        EXEC sp_executesql @sql;
    END;

    -- SysK
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'SysK'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD SysK NVARCHAR(50) NULL;';
        EXEC sp_executesql @sql;
    END;

    -- SyssLd
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'SyssLd'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD SyssLd DATETIME NULL;';
        EXEC sp_executesql @sql;
    END;

    -- IsDeleted
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'IsDeleted'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD IsDeleted BIT NULL;';
        EXEC sp_executesql @sql;
    END;

    FETCH NEXT FROM table_cursor INTO @tblname;
END;

CLOSE table_cursor;
DEALLOCATE table_cursor;
";

            ExcuteNonQuery(Con, commandText);



             commandText = @"
IF OBJECT_ID('dbo.ViewSoldItemsCache', 'U') IS NOT NULL
    DROP TABLE dbo.ViewSoldItemsCache;

SELECT * INTO dbo.ViewSoldItemsCache
FROM dbo.View_SoldItems;

CREATE INDEX IX_SoldItemsCache_Date ON dbo.ViewSoldItemsCache([Date]);
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'BarcodeSize'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add BarcodeSize int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'Name'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 alter column Name nvarchar(MAX) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"-- Index لتحسين البحث عن الطاولات حسب الفئة و Id
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_Tables_CategoryId_Id'
      AND object_id = OBJECT_ID(N'dbo.tbl_Tables')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_Tables_CategoryId_Id
    ON dbo.tbl_Tables (TableCategoryId, Id);
END

-- Index لتحسين البحث عن الفواتير حسب TableId و حالة الفاتورة
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_TableId_Status'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_TableId_Status
    ON dbo.tbl_SaleBills (TableId, IsDeleted, IsDone)
    INCLUDE (Id, is_refund, Count, PersonsCount, Printed, Client_Name, Client_Id, Session_Id, Date, type);
END

-- Index لتحسين البحث حسب الفرع و حالة الاسترجاع
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_BranchId_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_BranchId_IsRefund
    ON dbo.tbl_SaleBills (BranchId, is_refund);
END

-- Index لتحسين البحث حسب الفرع والتاريخ و حالة الاسترجاع (تقارير يومية)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_BranchId_Date_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_BranchId_Date_IsRefund
    ON dbo.tbl_SaleBills (BranchId, [Date], is_refund);
END

-- Index لتحسين البحث في نطاق الوردية ونوع الطلب
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_SessionId_Type_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_SessionId_Type_IsRefund
    ON dbo.tbl_SaleBills (Session_Id, [type], is_refund);
END

-- Index لتحسين البحث حسب الفرع ونوع الطلب والتاريخ
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_BranchId_Type_Date_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_BranchId_Type_Date_IsRefund
    ON dbo.tbl_SaleBills (BranchId, [type], [Date], is_refund);
END

-- Index لتسريع البحث حسب نوع الطلب فقط (تقارير)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_Type_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_Type_IsRefund
    ON dbo.tbl_SaleBills ([type], is_refund);
END

-- Index لتحسين البحث في الفواتير النشطة (IsDone / IsDeleted)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_TableId_IsDone_IsDeleted'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_TableId_IsDone_IsDeleted
    ON dbo.tbl_SaleBills (TableId, IsDone, IsDeleted);
END

-- لتسريع البحث حسب الجهاز والكاشير وحالة الجلسة
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_casher_sessions_Machine_Status_Casher'
      AND object_id = OBJECT_ID('dbo.tbl_casher_sessions')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_casher_sessions_Machine_Status_Casher
    ON dbo.tbl_casher_sessions (CacherMachineId, Status, Casher_Id)
    INCLUDE (Id, DateFrom);
END
-- لتسريع الربط مع tbl_casher_sessions
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_cashier_machines_Id'
      AND object_id = OBJECT_ID('dbo.tbl_cashier_machines')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_cashier_machines_Id
    ON dbo.tbl_cashier_machines (Id);
END

-- لتسريع الربط مع tbl_casher_sessions
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_users_Id'
      AND object_id = OBJECT_ID('dbo.tbl_users')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_users_Id
    ON dbo.tbl_users (Id);
END

";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[RoomDevices]')
                                          AND name = 'ImagePath'
                                 )
                                 begin
								 alter table RoomDevices
                                 add ImagePath nvarchar(MAX) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"
                            IF NOT EXISTS (
                                SELECT 1 
                                FROM sys.indexes 
                                WHERE name = 'IX_tbl_CategoriesGroupItem_Category_Group' 
                                  AND object_id = OBJECT_ID('dbo.tbl_CategoriesGroupItem')
                            )
                            BEGIN
                                CREATE INDEX IX_tbl_CategoriesGroupItem_Category_Group
                                ON dbo.tbl_CategoriesGroupItem (CategoryId, GroupId)
                                INCLUDE (IsDeleted);
                            END;
                            
                            ";
            ExcuteNonQuery(Con, commandText);

             commandText = @"
                           DECLARE @sql NVARCHAR(MAX) = N'';
                           
                           ;WITH cols AS (
                               SELECT 
                                   t.name AS TableName
                               FROM sys.columns c
                               JOIN sys.tables t ON c.object_id = t.object_id
                               WHERE c.name IN ('SysK', 'SyssLd')
                               GROUP BY t.name
                               HAVING COUNT(CASE WHEN c.name IN ('SysK','SyssLd') THEN 1 END) = 2
                           )
                           SELECT @sql = @sql + 
                               'UPDATE [' + TableName + '] ' +
                               'SET SysK = NULL, SyssLd = NULL ' +
                               'WHERE SysK NOT LIKE ''new_%'';' + CHAR(13)
                           FROM cols;
                           
                           EXEC sp_executesql @sql;
                           ";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'IsPermanentlyDeleted'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add IsPermanentlyDeleted bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER TABLE tbl_sale_bill_transactions
                                ALTER COLUMN DiscountPercent decimal(33, 20);
                                
                                ALTER TABLE tbl_sale_bill_transactions
                                ALTER COLUMN Quantity  decimal(33, 20);
                                
                                ALTER TABLE tbl_SaleBills
                                ALTER COLUMN DiscountPercent decimal(33, 20);";
            ExcuteNonQuery(Con, commandText);
            
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'BillNotes'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add BillNotes nvarchar(MAX) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'Locale'
                                 )
                                 begin
								 alter table tbl_branches
                                 add Locale nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowPriceAfterVat'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowPriceAfterVat bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"UPDATE tbl_branches
SET Locale = N'مصري'
WHERE Locale IS NULL;
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"UPDATE ph
SET ph.IsDeleted = 1
FROM ClientPhones ph
INNER JOIN tbl_clients cl ON ph.ClientId = cl.Id
WHERE cl.IsDeleted = 1;

UPDATE ad
SET ad.IsDeleted = 1
FROM ClientAddresses ad
INNER JOIN tbl_clients cl ON ad.ClientId = cl.Id
WHERE cl.IsDeleted = 1;
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[tbl_given_salaries](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NULL,
	[Value] [decimal](18, 2) NULL,
	[Date] [datetime] NULL,
	[BranchId] [int] NULL,
	[EmployeeId] [nvarchar](50) NULL,
	[SalaryId] [nvarchar](50) NULL,
	[UserId] [nvarchar](50) NULL,
	[SessionId] [nvarchar](50) NULL,
	[InsertDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[IsDeleted] [bit] NULL,
	[IsClosed] [bit] NULL,
 CONSTRAINT [PK_tbl_given_salaries] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_branches] FOREIGN KEY([BranchId])
REFERENCES [dbo].[tbl_branches] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_casher_sessions] FOREIGN KEY([SessionId])
REFERENCES [dbo].[tbl_casher_sessions] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[tbl_employees] ([ID])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_salary]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_salary] FOREIGN KEY([SalaryId])
REFERENCES [dbo].[tbl_salary] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_salary]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_salary]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_users] FOREIGN KEY([UserId])
REFERENCES [dbo].[tbl_users] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_users] ;";


            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]')
                                          AND name = 'GivenSalaryId'
                                 )
                                 begin
								 alter table tbl_employees_payments
                                 add GivenSalaryId nvarchar(50)  null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'HavePayRoll'
                                 )
                                 begin
								 alter table tbl_branches
                                 add HavePayRoll bit  null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_given_salaries]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments]  WITH CHECK ADD  CONSTRAINT [FK_tbl_employees_payments_tbl_given_salaries] FOREIGN KEY([GivenSalaryId])
REFERENCES [dbo].[tbl_given_salaries] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_given_salaries]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments] CHECK CONSTRAINT [FK_tbl_employees_payments_tbl_given_salaries]
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'IsDeliveryPrinter'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add IsDeliveryPrinter bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'AutoFinshSalaOreder'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add AutoFinshSalaOreder bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'Delivery_Printer_Name'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add Delivery_Printer_Name nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF OBJECT_ID('dbo.transactionsView', 'V') IS NOT NULL
BEGIN
    EXEC('
    ALTER VIEW dbo.transactionsView
    AS
    SELECT
        t.Id,
        t.No,
        t.Product_Id,
        p.Barcode,
        p.Name,
        p.Category_Id,
        c.category_name,
        CASE WHEN sb.is_refund = 1 THEN -1 * t.Quantity ELSE t.Quantity END AS Quantity,
        sb.is_refund,
        CASE WHEN sb.is_refund = 1 THEN -1 * t.TotalPrice ELSE t.TotalPrice END AS TotalPrice,
        t.UnitId,
        u.Name AS unit_name,
        u.ParentUnitId,
        u.QuantityFromParent AS tr_QuantityFromParent,
        t.UnitPrice,
        t.DiscountPercent,
        t.DiscountValue,
        CASE WHEN sb.is_refund = 1 THEN -1 * (t.UnitPrice * t.Quantity)
             ELSE (t.UnitPrice * t.Quantity)
        END AS TotalBeforeDiscount,
        t.sale_bill_Id,
        sb.Count,
        sb.Date,
        sb.Client_Id,
        sb.Client_Name,
        sb.Client_Phone,
        sb.BranchId,
        b.branch_name,
        sb.IsDeleted,
        sb.CountPerSession,
        sb.VatPercent,
        sb.DiscountValue AS BillDiscountValue,
        sb.YearCount,
        u2.QuantityFromParent AS item_QuantityFromParent,
        u2.Name AS item_UnitName
    FROM dbo.tbl_sale_bill_transactions AS t
    INNER JOIN dbo.tbl_SaleBills AS sb ON sb.Id = t.sale_bill_Id
    INNER JOIN dbo.tbl_product AS p ON p.Id = t.Product_Id
    INNER JOIN dbo.tbl_categories AS c ON c.Id = p.Category_Id
    INNER JOIN dbo.tbl_units AS u ON u.Id = t.UnitId
    INNER JOIN dbo.tbl_units AS u2 ON u2.Id = p.UnitId
    LEFT JOIN dbo.tbl_clients AS cl ON cl.Id = sb.Client_Id
    INNER JOIN dbo.tbl_branches AS b ON b.Id = sb.BranchId
    WHERE sb.IsDeleted = 0 OR sb.IsDeleted IS NULL
    ');
END
ELSE
BEGIN
    EXEC('
    CREATE VIEW dbo.transactionsView
    AS
    SELECT
        t.Id, t.No, t.Product_Id, p.Barcode, p.Name, p.Category_Id, c.category_name, CASE WHEN sb.is_refund = 1 THEN - 1 * t .Quantity ELSE t .Quantity END AS Quantity, sb.is_refund, 
                                                     CASE WHEN sb.is_refund = 1 THEN - 1 * t .TotalPrice ELSE t .TotalPrice END AS TotalPrice, t.UnitId, u.Name AS unit_name, u.ParentUnitId, u.QuantityFromParent AS tr_QuantityFromParent, t.UnitPrice, t.DiscountPercent, 
                                                     t.DiscountValue, CASE WHEN sb.is_refund = 1 THEN - 1 * (t .UnitPrice * t .Quantity) ELSE (t .UnitPrice * t .Quantity) END AS TotalBeforeDiscount, t.sale_bill_Id, sb.Count, sb.Date, sb.Client_Id, sb.Client_Name, sb.Client_Phone, 
                                                     sb.BranchId, b.branch_name, sb.IsDeleted, sb.CountPerSession, sb.VatPercent, sb.DiscountValue AS BillDiscountValue, sb.YearCount, u2.QuantityFromParent AS item_QuantityFromParent, u2.Name AS item_UnitName
                            FROM            dbo.tbl_sale_bill_transactions AS t INNER JOIN
                                                     dbo.tbl_SaleBills AS sb ON sb.Id = t.sale_bill_Id INNER JOIN
                                                     dbo.tbl_product AS p ON p.Id = t.Product_Id INNER JOIN
                                                     dbo.tbl_categories AS c ON c.Id = p.Category_Id INNER JOIN
                                                     dbo.tbl_units AS u ON u.Id = t.UnitId INNER JOIN
                                                     dbo.tbl_units AS u2 ON u2.Id = p.UnitId LEFT OUTER JOIN
                                                     dbo.tbl_clients AS cl ON cl.Id = sb.Client_Id INNER JOIN
                                                     dbo.tbl_branches AS b ON b.Id = sb.BranchId
                            WHERE        (sb.IsDeleted = 0) OR (sb.IsDeleted IS NULL)
    ');
END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_client_payments]')
                                          AND name = 'Notes'
                                 )
                                 begin
								 alter table tbl_client_payments
                                 add Notes nvarchar(Max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
        }
        
        //private static void ExcuteNonQuery(SqlConnection Con, string commandText)
        //{
        //    if (Con.State != System.Data.ConnectionState.Open)
        //    {
        //        Con.Open();
        //    }
        //    SqlCommand command = new SqlCommand(commandText, Con);
        //    command.ExecuteNonQuery();
        //    if (Con.State == System.Data.ConnectionState.Open)
        //    {
        //        Con.Close();
        //    }
        //}

        private static void ExcuteNonQuery(SqlConnection con, string commandText)
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                using (SqlCommand command = new SqlCommand(commandText, con))
                {
                    command.CommandTimeout = 10000; // ثانيتين دقيقتين بدل 30 ثانية
                    command.ExecuteNonQuery();
                }
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}
