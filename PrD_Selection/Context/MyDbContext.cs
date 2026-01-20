using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PrD_Selection.Entities;

namespace PrD_Selection.Context;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<CriticalThresholdTemplate> CriticalThresholdTemplates { get; set; }

    public virtual DbSet<Maintenance> Maintenances { get; set; }

    public virtual DbSet<Model> Models { get; set; }

    public virtual DbSet<NotificationTemplate> NotificationTemplates { get; set; }

    public virtual DbSet<Operator> Operators { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<PaymentType> PaymentTypes { get; set; }

    public virtual DbSet<Place> Places { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<ServicePriority> ServicePriorities { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VendingMachine> VendingMachines { get; set; }

    public virtual DbSet<VendingmashinePaymenttype> VendingmashinePaymenttypes { get; set; }

    public virtual DbSet<WorkMode> WorkModes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseLazyLoadingProxies().UseNpgsql("Host=localhost;Port=5432;Database=prdbselection;Username=postgres;Password=123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("company_pk");

            entity.ToTable("company");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.Company1).HasColumnName("company");
        });

        modelBuilder.Entity<CriticalThresholdTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("critical_threshold_template_pk");

            entity.ToTable("critical_threshold_template");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.CriticalThresholdTemplate1).HasColumnName("critical_threshold_template");
        });

        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintenance_pk");

            entity.ToTable("maintenance");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ColumnName).HasColumnName("column_name");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.FullNameId).HasColumnName("full_name_id");
            entity.Property(e => e.IssuesFound).HasColumnName("issues_found");
            entity.Property(e => e.VendingMachineId).HasColumnName("vending_machine_id");
            entity.Property(e => e.WorkDescription).HasColumnName("work_description");

            entity.HasOne(d => d.FullName).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.FullNameId)
                .HasConstraintName("maintenance_users_id_fk");

            entity.HasOne(d => d.VendingMachine).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.VendingMachineId)
                .HasConstraintName("maintenance_vending_machines_id_fk");
        });

        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("model_pk");

            entity.ToTable("model");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.Model1).HasColumnName("model");
        });

        modelBuilder.Entity<NotificationTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notification_template_pk");

            entity.ToTable("notification_template");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.NotificationTemplate1).HasColumnName("notification_template");
        });

        modelBuilder.Entity<Operator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("operator_pk");

            entity.ToTable("operator");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Operator1).HasColumnName("operator");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("payment_method_pk");

            entity.ToTable("payment_method");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.PaymentMethod1).HasColumnName("payment_method");
        });

        modelBuilder.Entity<PaymentType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("payment_type_pk");

            entity.ToTable("payment_type");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.PaymentType1).HasColumnName("payment_type");
        });

        modelBuilder.Entity<Place>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("place_pk");

            entity.ToTable("place");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.Place1).HasColumnName("place");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_pk");

            entity.ToTable("products");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.MinStock).HasColumnName("min_stock");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.QuantityAvailable).HasColumnName("quantity_available");
            entity.Property(e => e.SalesTrend).HasColumnName("sales_trend");
            entity.Property(e => e.VendingMachineId).HasColumnName("vending_machine_id");

            entity.HasOne(d => d.VendingMachine).WithMany(p => p.Products)
                .HasForeignKey(d => d.VendingMachineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_vending_machines_id_fk");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_pk");

            entity.ToTable("role");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.Role1).HasColumnName("role");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sales_pk");

            entity.ToTable("sales");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.PaymentMethodid).HasColumnName("payment_methodid");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Timestamp).HasColumnName("timestamp");
            entity.Property(e => e.TotalPrice).HasColumnName("total_price");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Sales)
                .HasForeignKey(d => d.PaymentMethodid)
                .HasConstraintName("sales_payment_method_id_fk");

            entity.HasOne(d => d.Product).WithMany(p => p.Sales)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("sales_products_id_fk");
        });

        modelBuilder.Entity<ServicePriority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("service_priority_pk");

            entity.ToTable("service_priority");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.ServicePriority1).HasColumnName("service_priority");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("status_pk");

            entity.ToTable("status");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.Status1).HasColumnName("status");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pk");

            entity.ToTable("users");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.Id2).HasColumnName("id2");
            entity.Property(e => e.IsEngineer).HasColumnName("is_engineer");
            entity.Property(e => e.IsOperator).HasColumnName("is_operator");
            entity.Property(e => e.Ismanager).HasColumnName("ismanager");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.Roleid).HasColumnName("roleid");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.Roleid)
                .HasConstraintName("users_role_id_fk");
        });

        modelBuilder.Entity<VendingMachine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("vending_machines_pk");

            entity.ToTable("vending_machines");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.Companyid).HasColumnName("companyid");
            entity.Property(e => e.Coordinates).HasColumnName("coordinates");
            entity.Property(e => e.CriticalThresholdTemplateid).HasColumnName("critical_threshold_templateid");
            entity.Property(e => e.Engineerid).HasColumnName("engineerid");
            entity.Property(e => e.InstallDate).HasColumnName("install_date");
            entity.Property(e => e.KitOnlineId).HasColumnName("kit_online_id");
            entity.Property(e => e.LastMaintenanceDate).HasColumnName("last_maintenance_date");
            entity.Property(e => e.Location).HasColumnName("location");
            entity.Property(e => e.Managerid).HasColumnName("managerid");
            entity.Property(e => e.Modelid).HasColumnName("modelid");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.NotificationTemplateid).HasColumnName("notification_templateid");
            entity.Property(e => e.Operatorid).HasColumnName("operatorid");
            entity.Property(e => e.Placeid).HasColumnName("placeid");
            entity.Property(e => e.RfidCashCollection).HasColumnName("rfid_cash_collection");
            entity.Property(e => e.RfidLoading).HasColumnName("rfid_loading");
            entity.Property(e => e.RfidService).HasColumnName("rfid_service");
            entity.Property(e => e.SerialNumber).HasColumnName("serial_number");
            entity.Property(e => e.ServicePriorityid).HasColumnName("service_priorityid");
            entity.Property(e => e.Statusid).HasColumnName("statusid");
            entity.Property(e => e.Technicianid).HasColumnName("technicianid");
            entity.Property(e => e.Timezone).HasColumnName("timezone");
            entity.Property(e => e.TotalIncome).HasColumnName("total_income");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WorkModeid).HasColumnName("work_modeid");
            entity.Property(e => e.WorkingHours).HasColumnName("working_hours");

            entity.HasOne(d => d.Company).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.Companyid)
                .HasConstraintName("vending_machines_company_id_fk");

            entity.HasOne(d => d.CriticalThresholdTemplate).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.CriticalThresholdTemplateid)
                .HasConstraintName("vending_machines_critical_threshold_template_id_fk");

            entity.HasOne(d => d.Engineer).WithMany(p => p.VendingMachineEngineers)
                .HasForeignKey(d => d.Engineerid)
                .HasConstraintName("vending_machines_users_id_fk_3");

            entity.HasOne(d => d.Manager).WithMany(p => p.VendingMachineManagers)
                .HasForeignKey(d => d.Managerid)
                .HasConstraintName("vending_machines_users_id_fk_2");

            entity.HasOne(d => d.Model).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.Modelid)
                .HasConstraintName("vending_machines_model_id_fk");

            entity.HasOne(d => d.NotificationTemplate).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.NotificationTemplateid)
                .HasConstraintName("vending_machines_notification_template_id_fk");

            entity.HasOne(d => d.Operator).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.Operatorid)
                .HasConstraintName("vending_machines_operator_id_fk");

            entity.HasOne(d => d.Place).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.Placeid)
                .HasConstraintName("vending_machines_place_id_fk");

            entity.HasOne(d => d.ServicePriority).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.ServicePriorityid)
                .HasConstraintName("vending_machines_service_priority_id_fk");

            entity.HasOne(d => d.Status).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.Statusid)
                .HasConstraintName("vending_machines_status_id_fk");

            entity.HasOne(d => d.Technician).WithMany(p => p.VendingMachineTechnicians)
                .HasForeignKey(d => d.Technicianid)
                .HasConstraintName("vending_machines_users_id_fk_4");

            entity.HasOne(d => d.User).WithMany(p => p.VendingMachineUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("vending_machines_users_id_fk");

            entity.HasOne(d => d.WorkMode).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.WorkModeid)
                .HasConstraintName("vending_machines_work_mode_id_fk");
        });

        modelBuilder.Entity<VendingmashinePaymenttype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("vendingmashine_paymenttype_pk");

            entity.ToTable("vendingmashine_paymenttype");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.VendingMashineId).HasColumnName("vending_mashine_id");

            entity.HasOne(d => d.Payment).WithMany(p => p.VendingmashinePaymenttypes)
                .HasForeignKey(d => d.PaymentId)
                .HasConstraintName("vendingmashine_paymenttype_payment_type_id_fk");

            entity.HasOne(d => d.VendingMashine).WithMany(p => p.VendingmashinePaymenttypes)
                .HasForeignKey(d => d.VendingMashineId)
                .HasConstraintName("vendingmashine_paymenttype_vending_machines_id_fk");
        });

        modelBuilder.Entity<WorkMode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_mode_pk");

            entity.ToTable("work_mode");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, 0L, null, null, null)
                .HasColumnName("id");
            entity.Property(e => e.WorkMode1).HasColumnName("work_mode");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
