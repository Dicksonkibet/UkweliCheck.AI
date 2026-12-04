namespace UkweliCheck.Domain.Enums;

public enum SourceType { NewsWebsite = 1, Government, Parliament, PublicInstitution, PublicSocialMedia, OtherPublicSource }
public enum CollectionMethod { Rss = 1, Api, WebExtraction, Manual }
public enum ProcessingStatus { Pending = 0, Processing, Processed, Failed }
public enum DetectionMethod { AIExtracted = 1, UserSubmitted, ResearcherCreated, Imported }
public enum ClaimStatus { New = 0, PendingReview, Accepted, UnderInvestigation, Investigated, Closed, Rejected }
public enum EvidenceType { OfficialStatement = 1, GovernmentDocument, StatisticalRecord, NewsReport, ResearchPaper, PublicRecord, ExpertStatement, Other }
public enum EvidenceRelationship { Supports = 1, Contradicts, ProvidesContext, Inconclusive }
public enum FactCheckStatus { Draft = 0, ResearchComplete, SubmittedForReview, UnderReview, Approved, Published, Updated, Retracted }
public enum ReviewDecision { Approve = 1, RequestChanges, Reject }
