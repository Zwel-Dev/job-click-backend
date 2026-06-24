-- ============================================================================
--  Job Click Portal — MySQL 8 schema
--  Database + 65 tables
-- ============================================================================

CREATE DATABASE IF NOT EXISTS `job_click`
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE `job_click`;

-- Disable FK checks during creation so table order never matters.
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------------------------------------------------------
--  Schema (tables, indexes, foreign keys)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `migration_id` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `product_version` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk___ef_migrations_history` PRIMARY KEY (`migration_id`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `activity_logs` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `activity_type` longtext CHARACTER SET utf8mb4 NOT NULL,
    `description` longtext CHARACTER SET utf8mb4 NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_activity_logs` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `audit_logs` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NULL,
    `entity_type` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `entity_id` bigint NOT NULL,
    `company_id` bigint NULL,
    `action` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `old_value` longtext CHARACTER SET utf8mb4 NULL,
    `new_value` longtext CHARACTER SET utf8mb4 NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_audit_logs` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `companies` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_code` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `logo_url` longtext CHARACTER SET utf8mb4 NULL,
    `website` longtext CHARACTER SET utf8mb4 NULL,
    `industry` longtext CHARACTER SET utf8mb4 NULL,
    `company_size` varchar(40) CHARACTER SET utf8mb4 NULL,
    `description` longtext CHARACTER SET utf8mb4 NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `verified` tinyint(1) NOT NULL,
    `created_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    `deleted_at` datetime(6) NULL,
    CONSTRAINT `pk_companies` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `feature_flags` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `key` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `description` longtext CHARACTER SET utf8mb4 NULL,
    `enabled` tinyint(1) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_feature_flags` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `fraud_signals` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `type` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `severity` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `entity_type` longtext CHARACTER SET utf8mb4 NULL,
    `entity_id` bigint NULL,
    `entity_label` longtext CHARACTER SET utf8mb4 NULL,
    `detail` longtext CHARACTER SET utf8mb4 NULL,
    `resolved` tinyint(1) NOT NULL,
    `detected_at` datetime(6) NOT NULL,
    `resolved_at` datetime(6) NULL,
    CONSTRAINT `pk_fraud_signals` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `roles` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `code` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `description` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `pk_roles` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `skills` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `skill_code` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `category` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `pk_skills` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `subscription_plans` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `code` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `price` decimal(18,2) NOT NULL,
    `currency` longtext CHARACTER SET utf8mb4 NOT NULL,
    `billing_cycle` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `max_jobs` int NOT NULL,
    `max_recruiters` int NOT NULL,
    `candidate_search` tinyint(1) NOT NULL,
    `active` tinyint(1) NOT NULL,
    CONSTRAINT `pk_subscription_plans` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `users` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `uuid` char(36) COLLATE ascii_general_ci NOT NULL,
    `email` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `password_hash` longtext CHARACTER SET utf8mb4 NOT NULL,
    `full_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `phone` longtext CHARACTER SET utf8mb4 NULL,
    `profile_photo_url` longtext CHARACTER SET utf8mb4 NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `email_verified` tinyint(1) NOT NULL,
    `phone_verified` tinyint(1) NOT NULL,
    `last_login_at` datetime(6) NULL,
    `created_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    `deleted_at` datetime(6) NULL,
    CONSTRAINT `pk_users` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `company_locations` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `country` longtext CHARACTER SET utf8mb4 NOT NULL,
    `state` longtext CHARACTER SET utf8mb4 NULL,
    `city` longtext CHARACTER SET utf8mb4 NOT NULL,
    `address` longtext CHARACTER SET utf8mb4 NULL,
    `postal_code` longtext CHARACTER SET utf8mb4 NULL,
    `is_head_office` tinyint(1) NOT NULL,
    CONSTRAINT `pk_company_locations` PRIMARY KEY (`id`),
    CONSTRAINT `fk_company_locations_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `conversations` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_conversations` PRIMARY KEY (`id`),
    CONSTRAINT `fk_conversations_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `departments` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `description` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `pk_departments` PRIMARY KEY (`id`),
    CONSTRAINT `fk_departments_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `payment_methods` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `type` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `brand` longtext CHARACTER SET utf8mb4 NULL,
    `last4` longtext CHARACTER SET utf8mb4 NULL,
    `exp_month` int NULL,
    `exp_year` int NULL,
    `is_default` tinyint(1) NOT NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_payment_methods` PRIMARY KEY (`id`),
    CONSTRAINT `fk_payment_methods_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `talent_pools` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `description` longtext CHARACTER SET utf8mb4 NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_talent_pools` PRIMARY KEY (`id`),
    CONSTRAINT `fk_talent_pools_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `company_invitations` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `email` longtext CHARACTER SET utf8mb4 NOT NULL,
    `role_id` bigint NOT NULL,
    `token` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `invited_by_id` bigint NOT NULL,
    `accepted_user_id` bigint NULL,
    `expires_at` datetime(6) NOT NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_company_invitations` PRIMARY KEY (`id`),
    CONSTRAINT `fk_company_invitations_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_company_invitations_roles_role_id` FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `skill_aliases` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `skill_id` bigint NOT NULL,
    `alias_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_skill_aliases` PRIMARY KEY (`id`),
    CONSTRAINT `fk_skill_aliases_skills_skill_id` FOREIGN KEY (`skill_id`) REFERENCES `skills` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `subscription_plan_features` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `plan_id` bigint NOT NULL,
    `feature` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_subscription_plan_features` PRIMARY KEY (`id`),
    CONSTRAINT `fk_subscription_plan_features_subscription_plans_plan_id` FOREIGN KEY (`plan_id`) REFERENCES `subscription_plans` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `subscriptions` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `plan_id` bigint NOT NULL,
    `start_date` date NOT NULL,
    `end_date` date NULL,
    `auto_renew` tinyint(1) NOT NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_subscriptions` PRIMARY KEY (`id`),
    CONSTRAINT `fk_subscriptions_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_subscriptions_subscription_plans_plan_id` FOREIGN KEY (`plan_id`) REFERENCES `subscription_plans` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_profiles` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `headline` longtext CHARACTER SET utf8mb4 NULL,
    `summary` longtext CHARACTER SET utf8mb4 NULL,
    `career_objective` longtext CHARACTER SET utf8mb4 NULL,
    `date_of_birth` date NULL,
    `gender` longtext CHARACTER SET utf8mb4 NULL,
    `nationality` longtext CHARACTER SET utf8mb4 NULL,
    `address` longtext CHARACTER SET utf8mb4 NULL,
    `expected_salary` decimal(18,2) NULL,
    `salary_currency` longtext CHARACTER SET utf8mb4 NULL,
    `work_mode` varchar(40) CHARACTER SET utf8mb4 NULL,
    `profile_visibility` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `availability_status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `profile_completion` decimal(18,2) NOT NULL,
    `profile_views` int NOT NULL,
    `created_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_candidate_profiles` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_profiles_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `company_verifications` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `registration_no` longtext CHARACTER SET utf8mb4 NULL,
    `tax_no` longtext CHARACTER SET utf8mb4 NULL,
    `official_email` longtext CHARACTER SET utf8mb4 NULL,
    `website` longtext CHARACTER SET utf8mb4 NULL,
    `verification_status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `rejection_reason` longtext CHARACTER SET utf8mb4 NULL,
    `verified_by_id` bigint NULL,
    `submitted_at` datetime(6) NULL,
    `verified_at` datetime(6) NULL,
    CONSTRAINT `pk_company_verifications` PRIMARY KEY (`id`),
    CONSTRAINT `fk_company_verifications_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_company_verifications_users_verified_by_id` FOREIGN KEY (`verified_by_id`) REFERENCES `users` (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `notification_preferences` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `category` longtext CHARACTER SET utf8mb4 NOT NULL,
    `in_app` tinyint(1) NOT NULL,
    `email` tinyint(1) NOT NULL,
    `sms` tinyint(1) NOT NULL,
    `push` tinyint(1) NOT NULL,
    CONSTRAINT `pk_notification_preferences` PRIMARY KEY (`id`),
    CONSTRAINT `fk_notification_preferences_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `notifications` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `title` longtext CHARACTER SET utf8mb4 NOT NULL,
    `type` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `content` longtext CHARACTER SET utf8mb4 NULL,
    `link` longtext CHARACTER SET utf8mb4 NULL,
    `entity_type` longtext CHARACTER SET utf8mb4 NULL,
    `entity_id` bigint NULL,
    `is_read` tinyint(1) NOT NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_notifications` PRIMARY KEY (`id`),
    CONSTRAINT `fk_notifications_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `onboarding_surveys` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `role_applied_for` longtext CHARACTER SET utf8mb4 NOT NULL,
    `reason_for_job_search` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `job_type_preference` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `work_mode_preference` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `experience_level` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `skills_keywords` json NOT NULL,
    `completed_at` datetime(6) NULL,
    CONSTRAINT `pk_onboarding_surveys` PRIMARY KEY (`id`),
    CONSTRAINT `fk_onboarding_surveys_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `password_reset_tokens` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `token_hash` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `expires_at` datetime(6) NOT NULL,
    `used_at` datetime(6) NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_password_reset_tokens` PRIMARY KEY (`id`),
    CONSTRAINT `fk_password_reset_tokens_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `refresh_tokens` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `token_hash` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `user_agent` longtext CHARACTER SET utf8mb4 NULL,
    `ip_address` longtext CHARACTER SET utf8mb4 NULL,
    `expires_at` datetime(6) NOT NULL,
    `revoked_at` datetime(6) NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_refresh_tokens` PRIMARY KEY (`id`),
    CONSTRAINT `fk_refresh_tokens_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `search_histories` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `search_type` longtext CHARACTER SET utf8mb4 NOT NULL,
    `keywords` longtext CHARACTER SET utf8mb4 NULL,
    `filters` longtext CHARACTER SET utf8mb4 NULL,
    `searched_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_search_histories` PRIMARY KEY (`id`),
    CONSTRAINT `fk_search_histories_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `user_roles` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `role_id` bigint NOT NULL,
    `company_id` bigint NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_user_roles` PRIMARY KEY (`id`),
    CONSTRAINT `fk_user_roles_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`),
    CONSTRAINT `fk_user_roles_roles_role_id` FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_user_roles_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `verification_tokens` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `channel` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `code_hash` longtext CHARACTER SET utf8mb4 NOT NULL,
    `expires_at` datetime(6) NOT NULL,
    `consumed_at` datetime(6) NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_verification_tokens` PRIMARY KEY (`id`),
    CONSTRAINT `fk_verification_tokens_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `conversation_participants` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `conversation_id` bigint NOT NULL,
    `user_id` bigint NOT NULL,
    `last_read_at` datetime(6) NULL,
    CONSTRAINT `pk_conversation_participants` PRIMARY KEY (`id`),
    CONSTRAINT `fk_conversation_participants_conversations_conversation_id` FOREIGN KEY (`conversation_id`) REFERENCES `conversations` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_conversation_participants_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `messages` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `conversation_id` bigint NOT NULL,
    `sender_id` bigint NOT NULL,
    `message_type` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `body` longtext CHARACTER SET utf8mb4 NULL,
    `interview_id` bigint NULL,
    `sent_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_messages` PRIMARY KEY (`id`),
    CONSTRAINT `fk_messages_conversations_conversation_id` FOREIGN KEY (`conversation_id`) REFERENCES `conversations` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `jobs` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `company_id` bigint NOT NULL,
    `department_id` bigint NULL,
    `recruiter_id` bigint NOT NULL,
    `title` longtext CHARACTER SET utf8mb4 NOT NULL,
    `employment_type` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `work_mode` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `seniority_level` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `description` longtext CHARACTER SET utf8mb4 NULL,
    `requirements` longtext CHARACTER SET utf8mb4 NULL,
    `salary_min` decimal(18,2) NULL,
    `salary_max` decimal(18,2) NULL,
    `currency` longtext CHARACTER SET utf8mb4 NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `approval_stage` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `flagged` tinyint(1) NOT NULL,
    `flag_reason` longtext CHARACTER SET utf8mb4 NULL,
    `duplicate_of_id` bigint NULL,
    `view_count` int NOT NULL,
    `published_at` datetime(6) NULL,
    `expired_at` datetime(6) NULL,
    `created_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    `deleted_at` datetime(6) NULL,
    CONSTRAINT `pk_jobs` PRIMARY KEY (`id`),
    CONSTRAINT `fk_jobs_companies_company_id` FOREIGN KEY (`company_id`) REFERENCES `companies` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_jobs_departments_department_id` FOREIGN KEY (`department_id`) REFERENCES `departments` (`id`),
    CONSTRAINT `fk_jobs_users_recruiter_id` FOREIGN KEY (`recruiter_id`) REFERENCES `users` (`id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `payments` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `subscription_id` bigint NOT NULL,
    `payment_method_id` bigint NULL,
    `amount` decimal(18,2) NOT NULL,
    `currency` longtext CHARACTER SET utf8mb4 NOT NULL,
    `payment_method_label` longtext CHARACTER SET utf8mb4 NULL,
    `payment_status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `paid_at` datetime(6) NULL,
    CONSTRAINT `pk_payments` PRIMARY KEY (`id`),
    CONSTRAINT `fk_payments_payment_methods_payment_method_id` FOREIGN KEY (`payment_method_id`) REFERENCES `payment_methods` (`id`),
    CONSTRAINT `fk_payments_subscriptions_subscription_id` FOREIGN KEY (`subscription_id`) REFERENCES `subscriptions` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_certifications` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `certification_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `issuer` longtext CHARACTER SET utf8mb4 NULL,
    `issue_date` date NULL,
    `expiry_date` date NULL,
    CONSTRAINT `pk_candidate_certifications` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_certifications_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_educations` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `institution` longtext CHARACTER SET utf8mb4 NOT NULL,
    `degree` longtext CHARACTER SET utf8mb4 NOT NULL,
    `major` longtext CHARACTER SET utf8mb4 NULL,
    `gpa` decimal(18,2) NULL,
    `graduation_year` int NULL,
    CONSTRAINT `pk_candidate_educations` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_educations_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_experiences` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `company_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `job_title` longtext CHARACTER SET utf8mb4 NOT NULL,
    `start_date` date NULL,
    `end_date` date NULL,
    `current_job` tinyint(1) NOT NULL,
    `responsibilities` longtext CHARACTER SET utf8mb4 NULL,
    `achievements` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `pk_candidate_experiences` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_experiences_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_portfolios` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `platform` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `url` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_candidate_portfolios` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_portfolios_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_preferred_employment_types` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `employment_type` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_candidate_preferred_employment_types` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_preferred_employment_types_candidate_profiles_cand` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_preferred_locations` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `location` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_candidate_preferred_locations` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_preferred_locations_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_preferred_titles` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `title` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_candidate_preferred_titles` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_preferred_titles_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_profile_views` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `viewer_user_id` bigint NULL,
    `viewed_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_candidate_profile_views` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_profile_views_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_skills` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `skill_id` bigint NOT NULL,
    `proficiency_level` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `years_experience` int NOT NULL,
    CONSTRAINT `pk_candidate_skills` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_skills_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_candidate_skills_skills_skill_id` FOREIGN KEY (`skill_id`) REFERENCES `skills` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `resumes` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `file_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `file_url` longtext CHARACTER SET utf8mb4 NOT NULL,
    `size_bytes` bigint NOT NULL,
    `mime_type` longtext CHARACTER SET utf8mb4 NULL,
    `is_default` tinyint(1) NOT NULL,
    `uploaded_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_resumes` PRIMARY KEY (`id`),
    CONSTRAINT `fk_resumes_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `talent_pool_candidates` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `talent_pool_id` bigint NOT NULL,
    `candidate_id` bigint NOT NULL,
    `added_by_id` bigint NULL,
    `added_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_talent_pool_candidates` PRIMARY KEY (`id`),
    CONSTRAINT `fk_talent_pool_candidates_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_talent_pool_candidates_talent_pools_talent_pool_id` FOREIGN KEY (`talent_pool_id`) REFERENCES `talent_pools` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `verification_documents` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `verification_id` bigint NOT NULL,
    `label` longtext CHARACTER SET utf8mb4 NOT NULL,
    `file_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `file_url` longtext CHARACTER SET utf8mb4 NOT NULL,
    `uploaded_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_verification_documents` PRIMARY KEY (`id`),
    CONSTRAINT `fk_verification_documents_company_verifications_verification_id` FOREIGN KEY (`verification_id`) REFERENCES `company_verifications` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `message_attachments` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `message_id` bigint NOT NULL,
    `file_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `file_url` longtext CHARACTER SET utf8mb4 NOT NULL,
    `size_bytes` bigint NULL,
    CONSTRAINT `pk_message_attachments` PRIMARY KEY (`id`),
    CONSTRAINT `fk_message_attachments_messages_message_id` FOREIGN KEY (`message_id`) REFERENCES `messages` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `candidate_match_scores` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `recruiter_id` bigint NOT NULL,
    `candidate_id` bigint NOT NULL,
    `job_id` bigint NOT NULL,
    `match_score` decimal(18,2) NOT NULL,
    `calculated_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_candidate_match_scores` PRIMARY KEY (`id`),
    CONSTRAINT `fk_candidate_match_scores_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_candidate_match_scores_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `job_approval_histories` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `job_id` bigint NOT NULL,
    `stage` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `action` longtext CHARACTER SET utf8mb4 NOT NULL,
    `actor_id` bigint NOT NULL,
    `reason` longtext CHARACTER SET utf8mb4 NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_job_approval_histories` PRIMARY KEY (`id`),
    CONSTRAINT `fk_job_approval_histories_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `job_benefits` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `job_id` bigint NOT NULL,
    `benefit_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `description` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `pk_job_benefits` PRIMARY KEY (`id`),
    CONSTRAINT `fk_job_benefits_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `job_locations` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `job_id` bigint NOT NULL,
    `country` longtext CHARACTER SET utf8mb4 NOT NULL,
    `state` longtext CHARACTER SET utf8mb4 NULL,
    `city` longtext CHARACTER SET utf8mb4 NOT NULL,
    `address` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `pk_job_locations` PRIMARY KEY (`id`),
    CONSTRAINT `fk_job_locations_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `job_match_scores` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `job_id` bigint NOT NULL,
    `total_score` decimal(18,2) NOT NULL,
    `skill_score` decimal(18,2) NOT NULL,
    `experience_score` decimal(18,2) NOT NULL,
    `location_score` decimal(18,2) NOT NULL,
    `salary_score` decimal(18,2) NOT NULL,
    `education_score` decimal(18,2) NOT NULL,
    `calculated_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_job_match_scores` PRIMARY KEY (`id`),
    CONSTRAINT `fk_job_match_scores_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_job_match_scores_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `job_screening_questions` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `job_id` bigint NOT NULL,
    `type` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `prompt` longtext CHARACTER SET utf8mb4 NOT NULL,
    `required` tinyint(1) NOT NULL,
    `options` json NULL,
    `sort_order` int NOT NULL,
    CONSTRAINT `pk_job_screening_questions` PRIMARY KEY (`id`),
    CONSTRAINT `fk_job_screening_questions_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `job_skills` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `job_id` bigint NOT NULL,
    `skill_id` bigint NOT NULL,
    `required` tinyint(1) NOT NULL,
    `weight` int NOT NULL,
    CONSTRAINT `pk_job_skills` PRIMARY KEY (`id`),
    CONSTRAINT `fk_job_skills_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_job_skills_skills_skill_id` FOREIGN KEY (`skill_id`) REFERENCES `skills` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `job_views` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `job_id` bigint NOT NULL,
    `user_id` bigint NULL,
    `viewed_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_job_views` PRIMARY KEY (`id`),
    CONSTRAINT `fk_job_views_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `recommendation_logs` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `job_id` bigint NOT NULL,
    `recommendation_type` longtext CHARACTER SET utf8mb4 NOT NULL,
    `score` decimal(18,2) NOT NULL,
    `generated_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_recommendation_logs` PRIMARY KEY (`id`),
    CONSTRAINT `fk_recommendation_logs_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_recommendation_logs_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `saved_jobs` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `candidate_id` bigint NOT NULL,
    `job_id` bigint NOT NULL,
    `saved_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_saved_jobs` PRIMARY KEY (`id`),
    CONSTRAINT `fk_saved_jobs_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_saved_jobs_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `invoices` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `subscription_id` bigint NOT NULL,
    `payment_id` bigint NULL,
    `invoice_no` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `amount` decimal(18,2) NOT NULL,
    `currency` longtext CHARACTER SET utf8mb4 NOT NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `issued_at` date NULL,
    `due_at` date NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_invoices` PRIMARY KEY (`id`),
    CONSTRAINT `fk_invoices_payments_payment_id` FOREIGN KEY (`payment_id`) REFERENCES `payments` (`id`),
    CONSTRAINT `fk_invoices_subscriptions_subscription_id` FOREIGN KEY (`subscription_id`) REFERENCES `subscriptions` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `applications` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `job_id` bigint NOT NULL,
    `candidate_id` bigint NOT NULL,
    `resume_id` bigint NOT NULL,
    `application_status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `cover_note` longtext CHARACTER SET utf8mb4 NULL,
    `match_score` decimal(18,2) NULL,
    `applied_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_applications` PRIMARY KEY (`id`),
    CONSTRAINT `fk_applications_candidate_profiles_candidate_id` FOREIGN KEY (`candidate_id`) REFERENCES `candidate_profiles` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_applications_jobs_job_id` FOREIGN KEY (`job_id`) REFERENCES `jobs` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_applications_resumes_resume_id` FOREIGN KEY (`resume_id`) REFERENCES `resumes` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `application_notes` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `application_id` bigint NOT NULL,
    `author_id` bigint NOT NULL,
    `body` longtext CHARACTER SET utf8mb4 NOT NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_application_notes` PRIMARY KEY (`id`),
    CONSTRAINT `fk_application_notes_applications_application_id` FOREIGN KEY (`application_id`) REFERENCES `applications` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `application_screening_answers` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `application_id` bigint NOT NULL,
    `question_id` bigint NOT NULL,
    `answer` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_application_screening_answers` PRIMARY KEY (`id`),
    CONSTRAINT `fk_application_screening_answers_applications_application_id` FOREIGN KEY (`application_id`) REFERENCES `applications` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_application_screening_answers_job_screening_questions_questi` FOREIGN KEY (`question_id`) REFERENCES `job_screening_questions` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `application_status_histories` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `application_id` bigint NOT NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `changed_by_id` bigint NULL,
    `remarks` longtext CHARACTER SET utf8mb4 NULL,
    `changed_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_application_status_histories` PRIMARY KEY (`id`),
    CONSTRAINT `fk_application_status_histories_applications_application_id` FOREIGN KEY (`application_id`) REFERENCES `applications` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `application_tags` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `application_id` bigint NOT NULL,
    `tag` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `pk_application_tags` PRIMARY KEY (`id`),
    CONSTRAINT `fk_application_tags_applications_application_id` FOREIGN KEY (`application_id`) REFERENCES `applications` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `assessments` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `application_id` bigint NOT NULL,
    `name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `score` decimal(18,2) NULL,
    `remarks` longtext CHARACTER SET utf8mb4 NULL,
    `assigned_at` datetime(6) NOT NULL,
    `submitted_at` datetime(6) NULL,
    CONSTRAINT `pk_assessments` PRIMARY KEY (`id`),
    CONSTRAINT `fk_assessments_applications_application_id` FOREIGN KEY (`application_id`) REFERENCES `applications` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `interviews` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `application_id` bigint NOT NULL,
    `round_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `interview_type` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `scheduled_at` datetime(6) NOT NULL,
    `meeting_link` longtext CHARACTER SET utf8mb4 NULL,
    `status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `feedback` longtext CHARACTER SET utf8mb4 NULL,
    `created_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_interviews` PRIMARY KEY (`id`),
    CONSTRAINT `fk_interviews_applications_application_id` FOREIGN KEY (`application_id`) REFERENCES `applications` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `offers` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `application_id` bigint NOT NULL,
    `offered_salary` decimal(18,2) NOT NULL,
    `currency` longtext CHARACTER SET utf8mb4 NOT NULL,
    `joining_date` date NULL,
    `offer_status` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `notes` longtext CHARACTER SET utf8mb4 NULL,
    `offered_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    CONSTRAINT `pk_offers` PRIMARY KEY (`id`),
    CONSTRAINT `fk_offers_applications_application_id` FOREIGN KEY (`application_id`) REFERENCES `applications` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `interviewers` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `interview_id` bigint NOT NULL,
    `user_id` bigint NULL,
    `name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `email` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `pk_interviewers` PRIMARY KEY (`id`),
    CONSTRAINT `fk_interviewers_interviews_interview_id` FOREIGN KEY (`interview_id`) REFERENCES `interviews` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `ix_application_notes_application_id` ON `application_notes` (`application_id`);

CREATE INDEX `ix_application_screening_answers_application_id` ON `application_screening_answers` (`application_id`);

CREATE INDEX `ix_application_screening_answers_question_id` ON `application_screening_answers` (`question_id`);

CREATE INDEX `ix_application_status_histories_application_id` ON `application_status_histories` (`application_id`);

CREATE INDEX `ix_application_tags_application_id` ON `application_tags` (`application_id`);

CREATE INDEX `ix_applications_candidate_id` ON `applications` (`candidate_id`);

CREATE INDEX `ix_applications_job_id_application_status` ON `applications` (`job_id`, `application_status`);

CREATE UNIQUE INDEX `ix_applications_job_id_candidate_id` ON `applications` (`job_id`, `candidate_id`);

CREATE INDEX `ix_applications_resume_id` ON `applications` (`resume_id`);

CREATE INDEX `ix_assessments_application_id` ON `assessments` (`application_id`);

CREATE INDEX `ix_audit_logs_entity_type_entity_id` ON `audit_logs` (`entity_type`, `entity_id`);

CREATE INDEX `ix_candidate_certifications_candidate_id` ON `candidate_certifications` (`candidate_id`);

CREATE INDEX `ix_candidate_educations_candidate_id` ON `candidate_educations` (`candidate_id`);

CREATE INDEX `ix_candidate_experiences_candidate_id` ON `candidate_experiences` (`candidate_id`);

CREATE INDEX `ix_candidate_match_scores_candidate_id` ON `candidate_match_scores` (`candidate_id`);

CREATE INDEX `ix_candidate_match_scores_job_id` ON `candidate_match_scores` (`job_id`);

CREATE INDEX `ix_candidate_portfolios_candidate_id` ON `candidate_portfolios` (`candidate_id`);

CREATE INDEX `ix_candidate_preferred_employment_types_candidate_id` ON `candidate_preferred_employment_types` (`candidate_id`);

CREATE INDEX `ix_candidate_preferred_locations_candidate_id` ON `candidate_preferred_locations` (`candidate_id`);

CREATE INDEX `ix_candidate_preferred_titles_candidate_id` ON `candidate_preferred_titles` (`candidate_id`);

CREATE INDEX `ix_candidate_profile_views_candidate_id` ON `candidate_profile_views` (`candidate_id`);

CREATE UNIQUE INDEX `ix_candidate_profiles_user_id` ON `candidate_profiles` (`user_id`);

CREATE UNIQUE INDEX `ix_candidate_skills_candidate_id_skill_id` ON `candidate_skills` (`candidate_id`, `skill_id`);

CREATE INDEX `ix_candidate_skills_skill_id` ON `candidate_skills` (`skill_id`);

CREATE UNIQUE INDEX `ix_companies_company_code` ON `companies` (`company_code`);

CREATE INDEX `ix_company_invitations_company_id` ON `company_invitations` (`company_id`);

CREATE INDEX `ix_company_invitations_role_id` ON `company_invitations` (`role_id`);

CREATE UNIQUE INDEX `ix_company_invitations_token` ON `company_invitations` (`token`);

CREATE INDEX `ix_company_locations_company_id` ON `company_locations` (`company_id`);

CREATE INDEX `ix_company_verifications_company_id` ON `company_verifications` (`company_id`);

CREATE INDEX `ix_company_verifications_verified_by_id` ON `company_verifications` (`verified_by_id`);

CREATE UNIQUE INDEX `ix_conversation_participants_conversation_id_user_id` ON `conversation_participants` (`conversation_id`, `user_id`);

CREATE INDEX `ix_conversation_participants_user_id` ON `conversation_participants` (`user_id`);

CREATE INDEX `ix_conversations_company_id` ON `conversations` (`company_id`);

CREATE INDEX `ix_departments_company_id` ON `departments` (`company_id`);

CREATE UNIQUE INDEX `ix_feature_flags_key` ON `feature_flags` (`key`);

CREATE INDEX `ix_interviewers_interview_id` ON `interviewers` (`interview_id`);

CREATE INDEX `ix_interviews_application_id` ON `interviews` (`application_id`);

CREATE UNIQUE INDEX `ix_invoices_invoice_no` ON `invoices` (`invoice_no`);

CREATE INDEX `ix_invoices_payment_id` ON `invoices` (`payment_id`);

CREATE INDEX `ix_invoices_subscription_id` ON `invoices` (`subscription_id`);

CREATE INDEX `ix_job_approval_histories_job_id` ON `job_approval_histories` (`job_id`);

CREATE INDEX `ix_job_benefits_job_id` ON `job_benefits` (`job_id`);

CREATE INDEX `ix_job_locations_job_id` ON `job_locations` (`job_id`);

CREATE INDEX `ix_job_match_scores_candidate_id` ON `job_match_scores` (`candidate_id`);

CREATE INDEX `ix_job_match_scores_job_id` ON `job_match_scores` (`job_id`);

CREATE INDEX `ix_job_screening_questions_job_id` ON `job_screening_questions` (`job_id`);

CREATE UNIQUE INDEX `ix_job_skills_job_id_skill_id` ON `job_skills` (`job_id`, `skill_id`);

CREATE INDEX `ix_job_skills_skill_id` ON `job_skills` (`skill_id`);

CREATE INDEX `ix_job_views_job_id` ON `job_views` (`job_id`);

CREATE INDEX `ix_jobs_company_id` ON `jobs` (`company_id`);

CREATE INDEX `ix_jobs_department_id` ON `jobs` (`department_id`);

CREATE INDEX `ix_jobs_recruiter_id` ON `jobs` (`recruiter_id`);

CREATE INDEX `ix_jobs_status_published_at` ON `jobs` (`status`, `published_at`);

CREATE INDEX `ix_message_attachments_message_id` ON `message_attachments` (`message_id`);

CREATE INDEX `ix_messages_conversation_id` ON `messages` (`conversation_id`);

CREATE INDEX `ix_notification_preferences_user_id` ON `notification_preferences` (`user_id`);

CREATE INDEX `ix_notifications_user_id_is_read` ON `notifications` (`user_id`, `is_read`);

CREATE UNIQUE INDEX `ix_offers_application_id` ON `offers` (`application_id`);

CREATE UNIQUE INDEX `ix_onboarding_surveys_user_id` ON `onboarding_surveys` (`user_id`);

CREATE UNIQUE INDEX `ix_password_reset_tokens_token_hash` ON `password_reset_tokens` (`token_hash`);

CREATE INDEX `ix_password_reset_tokens_user_id` ON `password_reset_tokens` (`user_id`);

CREATE INDEX `ix_payment_methods_company_id` ON `payment_methods` (`company_id`);

CREATE INDEX `ix_payments_payment_method_id` ON `payments` (`payment_method_id`);

CREATE INDEX `ix_payments_subscription_id` ON `payments` (`subscription_id`);

CREATE INDEX `ix_recommendation_logs_job_id` ON `recommendation_logs` (`job_id`);

CREATE INDEX `ix_recommendation_logs_user_id` ON `recommendation_logs` (`user_id`);

CREATE UNIQUE INDEX `ix_refresh_tokens_token_hash` ON `refresh_tokens` (`token_hash`);

CREATE INDEX `ix_refresh_tokens_user_id` ON `refresh_tokens` (`user_id`);

CREATE INDEX `ix_resumes_candidate_id` ON `resumes` (`candidate_id`);

CREATE UNIQUE INDEX `ix_roles_code` ON `roles` (`code`);

CREATE UNIQUE INDEX `ix_saved_jobs_candidate_id_job_id` ON `saved_jobs` (`candidate_id`, `job_id`);

CREATE INDEX `ix_saved_jobs_job_id` ON `saved_jobs` (`job_id`);

CREATE INDEX `ix_search_histories_user_id` ON `search_histories` (`user_id`);

CREATE INDEX `ix_skill_aliases_skill_id` ON `skill_aliases` (`skill_id`);

CREATE UNIQUE INDEX `ix_skills_skill_code` ON `skills` (`skill_code`);

CREATE INDEX `ix_subscription_plan_features_plan_id` ON `subscription_plan_features` (`plan_id`);

CREATE UNIQUE INDEX `ix_subscription_plans_code` ON `subscription_plans` (`code`);

CREATE INDEX `ix_subscriptions_company_id` ON `subscriptions` (`company_id`);

CREATE INDEX `ix_subscriptions_plan_id` ON `subscriptions` (`plan_id`);

CREATE INDEX `ix_talent_pool_candidates_candidate_id` ON `talent_pool_candidates` (`candidate_id`);

CREATE INDEX `ix_talent_pool_candidates_talent_pool_id` ON `talent_pool_candidates` (`talent_pool_id`);

CREATE INDEX `ix_talent_pools_company_id` ON `talent_pools` (`company_id`);

CREATE INDEX `ix_user_roles_company_id` ON `user_roles` (`company_id`);

CREATE INDEX `ix_user_roles_role_id` ON `user_roles` (`role_id`);

CREATE UNIQUE INDEX `ix_user_roles_user_id_role_id_company_id` ON `user_roles` (`user_id`, `role_id`, `company_id`);

CREATE UNIQUE INDEX `ix_users_email` ON `users` (`email`);

CREATE UNIQUE INDEX `ix_users_uuid` ON `users` (`uuid`);

CREATE INDEX `ix_verification_documents_verification_id` ON `verification_documents` (`verification_id`);

CREATE INDEX `ix_verification_tokens_user_id` ON `verification_tokens` (`user_id`);

INSERT INTO `__EFMigrationsHistory` (`migration_id`, `product_version`)
VALUES ('20260624032655_InitialCreate', '8.0.8');

COMMIT;


SET FOREIGN_KEY_CHECKS = 1;

-- ----------------------------------------------------------------------------
--  Reference data seed (mirrors JobClick.Infrastructure DbSeeder)
--  Enum values are stored as their PascalCase C# name.
-- ----------------------------------------------------------------------------

INSERT INTO `roles` (`code`, `name`) VALUES
    ('PlatformAdmin',      'Platform Admin'),
    ('CompanyAdmin',       'Company Admin'),
    ('RecruitmentManager', 'Recruitment Manager'),
    ('Recruiter',          'Recruiter'),
    ('HiringManager',      'Hiring Manager'),
    ('Candidate',          'Candidate');

INSERT INTO `subscription_plans`
    (`id`, `code`, `name`, `price`, `currency`, `billing_cycle`, `max_jobs`, `max_recruiters`, `candidate_search`, `active`) VALUES
    (1, 'free',       'Free',       0.00,   'USD', 'Monthly', 3,          1,          0, 1),
    (2, 'business',   'Business',   99.00,  'USD', 'Monthly', 25,         10,         1, 1),
    (3, 'enterprise', 'Enterprise', 299.00, 'USD', 'Monthly', 2147483647, 2147483647, 1, 1);

INSERT INTO `subscription_plan_features` (`plan_id`, `feature`) VALUES
    (1, 'Limited job posts'),
    (1, 'Basic search'),
    (1, 'Basic analytics'),
    (2, 'More job posts'),
    (2, 'Candidate search'),
    (2, 'Advanced analytics'),
    (2, 'Talent pool'),
    (3, 'Unlimited jobs'),
    (3, 'Full ATS features'),
    (3, 'Team management'),
    (3, 'API access'),
    (3, 'Advanced reporting');

-- End of script.
