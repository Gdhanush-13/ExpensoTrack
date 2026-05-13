-- ExpensoTrack Redshift Analytics Schema

CREATE SCHEMA IF NOT EXISTS analytics;

-- Dimension Tables
CREATE TABLE analytics.dim_users (
    user_id       INT PRIMARY KEY,
    email         VARCHAR(256),
    first_name    VARCHAR(100),
    last_name     VARCHAR(100),
    role          VARCHAR(20),
    department_id INT,
    created_at    TIMESTAMP
) DISTSTYLE ALL;

CREATE TABLE analytics.dim_departments (
    department_id INT PRIMARY KEY,
    name          VARCHAR(200),
    budget_limit  DECIMAL(18,2),
    manager_id    INT
) DISTSTYLE ALL;

CREATE TABLE analytics.dim_categories (
    category_id INT PRIMARY KEY,
    name        VARCHAR(100),
    max_limit   DECIMAL(18,2)
) DISTSTYLE ALL;

-- Fact Table
CREATE TABLE analytics.fact_expenses (
    expense_id    INT PRIMARY KEY,
    title         VARCHAR(200),
    amount        DECIMAL(18,2),
    category_id   INT REFERENCES analytics.dim_categories(category_id),
    user_id       INT REFERENCES analytics.dim_users(user_id),
    department_id INT REFERENCES analytics.dim_departments(department_id),
    status        VARCHAR(20),
    submitted_at  TIMESTAMP,
    approved_at   TIMESTAMP,
    description   VARCHAR(1000)
) DISTKEY(department_id) SORTKEY(submitted_at);

-- Sample Aggregation Queries

-- Monthly spend by department
-- SELECT d.name AS department, DATE_TRUNC('month', f.submitted_at) AS month,
--        SUM(f.amount) AS total_spend, COUNT(*) AS expense_count
-- FROM analytics.fact_expenses f
-- JOIN analytics.dim_departments d ON f.department_id = d.department_id
-- WHERE f.status = 'Approved'
-- GROUP BY d.name, DATE_TRUNC('month', f.submitted_at)
-- ORDER BY month DESC, total_spend DESC;

-- Top spenders with running total
-- SELECT u.first_name || ' ' || u.last_name AS employee,
--        d.name AS department, SUM(f.amount) AS total_spent,
--        SUM(SUM(f.amount)) OVER (PARTITION BY d.name ORDER BY SUM(f.amount) DESC) AS running_total
-- FROM analytics.fact_expenses f
-- JOIN analytics.dim_users u ON f.user_id = u.user_id
-- JOIN analytics.dim_departments d ON f.department_id = d.department_id
-- WHERE f.status IN ('Approved', 'Reimbursed')
-- GROUP BY u.first_name, u.last_name, d.name
-- ORDER BY total_spent DESC;

-- Budget utilization percentage
-- SELECT d.name, d.budget_limit, COALESCE(SUM(f.amount), 0) AS actual_spend,
--        ROUND(COALESCE(SUM(f.amount), 0) / d.budget_limit * 100, 2) AS utilization_pct
-- FROM analytics.dim_departments d
-- LEFT JOIN analytics.fact_expenses f ON f.department_id = d.department_id AND f.status = 'Approved'
-- GROUP BY d.name, d.budget_limit
-- ORDER BY utilization_pct DESC;
