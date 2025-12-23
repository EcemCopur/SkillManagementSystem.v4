using System;
using System.Collections.Generic;
using SkillManagementSystem.Models;

namespace SkillManagementSystem.Services.DTOs
{
    // DEPARTMENT SKILLS INVENTORY 

    public class DepartmentSkillsInventoryReport
    {
        public Department Department { get; set; }
        public DateTime GeneratedDate { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalSkills { get; set; }
        public double AverageProficiencyLevel { get; set; }
        public List<SkillInventoryDetail> Skills { get; set; }

        public DepartmentSkillsInventoryReport()
        {
            Skills = new List<SkillInventoryDetail>();
        }
    }

    public class SkillInventoryDetail
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; }
        public int DevelopingCount { get; set; }
        public int CompetentCount { get; set; }
        public int AdvancedCount { get; set; }
        public int ExpertCount { get; set; }
        public int TotalEmployeesWithSkill { get; set; }
        public double DepartmentAverageProficiency { get; set; }
        public double CompanyAverageProficiency { get; set; }
        public string Status { get; set; } // "Strong", "Adequate", "Weak", "Critical"
        public bool IsCriticalSkill { get; set; } // Based on required by positions/processes
    }

    // WORKFORCE COMPOSITION 

    public class DepartmentWorkforceCompositionReport
    {
        public Department Department { get; set; }
        public DateTime GeneratedDate { get; set; }
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int TerminatedEmployees { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal AverageSalary { get; set; }
        public double AverageTenureYears { get; set; }
        public List<PositionLevelBreakdown> PositionLevels { get; set; }
        public List<TenureBucket> TenureDistribution { get; set; }
        public List<SalaryBucket> SalaryDistribution { get; set; }
        public double SkillsDiversityIndex { get; set; } // 0-100, higher = more diverse

        public DepartmentWorkforceCompositionReport()
        {
            PositionLevels = new List<PositionLevelBreakdown>();
            TenureDistribution = new List<TenureBucket>();
            SalaryDistribution = new List<SalaryBucket>();
        }
    }

    public class PositionLevelBreakdown
    {
        public int Level { get; set; }
        public string LevelName { get; set; } // "Entry", "Mid", "Senior", etc.
        public int EmployeeCount { get; set; }
        public int Capacity { get; set; }
        public decimal AverageSalary { get; set; }
        public List<string> PositionNames { get; set; }

        public PositionLevelBreakdown()
        {
            PositionNames = new List<string>();
        }
    }

    public class TenureBucket
    {
        public string Range { get; set; } // "0-1 years", "1-3 years", etc.
        public int EmployeeCount { get; set; }
        public double Percentage { get; set; }
    }

    public class SalaryBucket
    {
        public string Range { get; set; } // "$0-$50k", "$50k-$75k", etc.
        public int EmployeeCount { get; set; }
        public double Percentage { get; set; }
    }

    //PROCESS CAPABILITY 

    public class DepartmentProcessCapabilityReport
    {
        public Department Department { get; set; }
        public DateTime GeneratedDate { get; set; }
        public int TotalProcesses { get; set; }
        public int FullyCoveredProcesses { get; set; }
        public int PartiallyCoveredProcesses { get; set; }
        public int NoCoverageProcesses { get; set; }
        public double OverallCoveragePercentage { get; set; }
        public List<ProcessCapabilityDetail> Processes { get; set; }

        public DepartmentProcessCapabilityReport()
        {
            Processes = new List<ProcessCapabilityDetail>();
        }
    }

    public class ProcessCapabilityDetail
    {
        public Process Process { get; set; }
        public int CurrentCapableWorkers { get; set; }
        public int TargetWorkers { get; set; }
        public int WorkerGap { get; set; }
        public string RiskLevel { get; set; } // "Critical", "High", "Medium", "Low"
        public List<string> AssignedPositionNames { get; set; }
        public List<string> CapableEmployeeNames { get; set; }
        public List<MissingSkillForProcess> MissingSkills { get; set; }
        public string CoverageStatus { get; set; } // "Full", "Partial", "None"

        public ProcessCapabilityDetail()
        {
            AssignedPositionNames = new List<string>();
            CapableEmployeeNames = new List<string>();
            MissingSkills = new List<MissingSkillForProcess>();
        }
    }

    public class MissingSkillForProcess
    {
        public string SkillName { get; set; }
        public int RequiredLevel { get; set; }
        public int EmployeesWithSkill { get; set; }
        public int EmployeesAtRequiredLevel { get; set; }
    }

    // TRAINING NEEDS ANALYSIS

    public class DepartmentTrainingNeedsReport
    {
        public Department Department { get; set; }
        public DateTime GeneratedDate { get; set; }
        public int TotalSkillGaps { get; set; }
        public int CriticalGaps { get; set; }
        public int HighPriorityGaps { get; set; }
        public int MediumPriorityGaps { get; set; }
        public decimal EstimatedTotalTrainingCost { get; set; }
        public int EstimatedTotalTrainingHours { get; set; }
        public List<TrainingNeedDetail> TrainingNeeds { get; set; }
        public List<RecommendedTraining> RecommendedTrainings { get; set; }

        public DepartmentTrainingNeedsReport()
        {
            TrainingNeeds = new List<TrainingNeedDetail>();
            RecommendedTrainings = new List<RecommendedTraining>();
        }
    }

    public class TrainingNeedDetail
    {
        public string SkillName { get; set; }
        public int SkillId { get; set; }
        public int EmployeesNeedingTraining { get; set; }
        public string Priority { get; set; } // "Critical", "High", "Medium", "Low"
        public string Reason { get; set; } // Why this is needed
        public int ProcessesImpacted { get; set; }
        public int PositionsRequiring { get; set; }
        public decimal EstimatedCost { get; set; }
    }

    public class RecommendedTraining
    {
        public Training Training { get; set; }
        public int EligibleEmployees { get; set; }
        public List<string> SkillsAddressed { get; set; }
        public int GapsClosed { get; set; }
        public int ProcessesEnabled { get; set; }
        public decimal ROI { get; set; } // Return on Investment score
        public string Priority { get; set; }

        public RecommendedTraining()
        {
            SkillsAddressed = new List<string>();
        }
    }

    //COST ANALYSIS 

    public class DepartmentCostAnalysisReport
    {
        public Department Department { get; set; }
        public DateTime GeneratedDate { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        // Payroll Costs
        public decimal TotalPayroll { get; set; }
        public decimal AverageSalaryPerEmployee { get; set; }
        public decimal PayrollByLevel { get; set; }

        // Training Costs
        public decimal TotalTrainingInvestment { get; set; }
        public decimal TrainingCostPerEmployee { get; set; }
        public int TotalTrainingHours { get; set; }
        public List<TrainingCostDetail> TrainingCosts { get; set; }

        // Hiring Costs
        public decimal TotalHiringCosts { get; set; }
        public int NewHiresCount { get; set; }
        public decimal AverageCostPerHire { get; set; }

        // Process Costs
        public List<ProcessCostDetail> ProcessCosts { get; set; }

        // Projections
        public decimal ProjectedAnnualCost { get; set; }
        public decimal BudgetVariance { get; set; }

        public DepartmentCostAnalysisReport()
        {
            TrainingCosts = new List<TrainingCostDetail>();
            ProcessCosts = new List<ProcessCostDetail>();
        }
    }

    public class TrainingCostDetail
    {
        public string TrainingName { get; set; }
        public int EmployeesCompleted { get; set; }
        public decimal TotalCost { get; set; }
        public int TotalHours { get; set; }
        public List<string> SkillsGained { get; set; }

        public TrainingCostDetail()
        {
            SkillsGained = new List<string>();
        }
    }

    public class ProcessCostDetail
    {
        public string ProcessName { get; set; }
        public int CapableWorkers { get; set; }
        public decimal CostToMaintainCapability { get; set; } // Training + salaries
        
    }

    // DASHBOARD 

    public class DashboardData
    {
        public DateTime GeneratedDate { get; set; }

        // Key Metrics
        public WorkforceHealthMetrics WorkforceHealth { get; set; }
        public TrainingInvestmentMetrics TrainingInvestment { get; set; }
        public RiskIndicators RiskIndicators { get; set; }
        public RecruitmentStatus RecruitmentStatus { get; set; }

        // Charts Data
        public List<SkillDistributionData> SkillsDistribution { get; set; }
        public List<DepartmentCapabilityData> DepartmentCapabilities { get; set; }
        public List<TrainingPipelineData> TrainingPipeline { get; set; }
        public List<VacancyTrendData> VacancyTrends { get; set; }

        public DashboardData()
        {
            SkillsDistribution = new List<SkillDistributionData>();
            DepartmentCapabilities = new List<DepartmentCapabilityData>();
            TrainingPipeline = new List<TrainingPipelineData>();
            VacancyTrends = new List<VacancyTrendData>();
        }
    }

    public class WorkforceHealthMetrics
    {
        public int TotalEmployees { get; set; }
        public int TotalCapacity { get; set; }
        public double CapacityUtilization { get; set; } // Percentage
        public double SkillsCoveragePercentage { get; set; }
        public int CriticalSkillGaps { get; set; }
        public string HealthStatus { get; set; } // "Excellent", "Good", "Fair", "Poor"
    }

    public class TrainingInvestmentMetrics
    {
        public decimal TotalBudgetSpent { get; set; }
        public int EmployeesInTraining { get; set; }
        public double AverageHoursPerEmployee { get; set; }
        public int TrainingsCompleted { get; set; }
        public int SkillsImproved { get; set; }
    }

    public class RiskIndicators
    {
        public int SinglePointOfFailureProcesses { get; set; }
        public int PositionsWithZeroCandidates { get; set; }
        public int HighPrioritySkillGaps { get; set; }
        public int ProcessesAtRisk { get; set; }
        public string OverallRiskLevel { get; set; } // "Low", "Medium", "High", "Critical"
    }

    public class RecruitmentStatus
    {
        public int OpenPositions { get; set; }
        public double AverageDaysToFill { get; set; }
        public int InternalHires { get; set; }
        public int ExternalHires { get; set; }
        public double InternalHirePercentage { get; set; }
    }

    public class SkillDistributionData
    {
        public string SkillName { get; set; }
        public int DevelopingCount { get; set; }
        public int CompetentCount { get; set; }
        public int AdvancedCount { get; set; }
        public int ExpertCount { get; set; }
    }

    public class DepartmentCapabilityData
    {
        public string DepartmentName { get; set; }
        public double FullyCoveredPercentage { get; set; }
        public double PartiallyCoveredPercentage { get; set; }
        public double NoCoveragePercentage { get; set; }
    }

    public class TrainingPipelineData
    {
        public string TrainingName { get; set; }
        public DateTime ScheduledDate { get; set; }
        public int EnrolledEmployees { get; set; }
        public List<string> SkillsToImprove { get; set; }

        public TrainingPipelineData()
        {
            SkillsToImprove = new List<string>();
        }
    }

    public class VacancyTrendData
    {
        public DateTime Date { get; set; }
        public string DepartmentName { get; set; }
        public int OpenPositions { get; set; }
    }
}