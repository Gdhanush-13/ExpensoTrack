terraform {
  required_version = ">= 1.5.0"
  required_providers {
    aws = { source = "hashicorp/aws", version = "~> 5.0" }
  }
  backend "s3" {
    bucket = "expensotrack-terraform-state"
    key    = "prod/terraform.tfstate"
    region = "us-east-1"
  }
}

provider "aws" {
  region = var.aws_region
}

# VPC
module "vpc" {
  source  = "terraform-aws-modules/vpc/aws"
  version = "~> 5.0"

  name = "expensotrack-vpc"
  cidr = "10.0.0.0/16"

  azs             = ["${var.aws_region}a", "${var.aws_region}b"]
  private_subnets = ["10.0.1.0/24", "10.0.2.0/24"]
  public_subnets  = ["10.0.101.0/24", "10.0.102.0/24"]

  enable_nat_gateway   = true
  single_nat_gateway   = true
  enable_dns_hostnames = true

  tags = { Project = "ExpensoTrack", Environment = var.environment }
}

# RDS SQL Server
resource "aws_db_subnet_group" "main" {
  name       = "expensotrack-db-subnet"
  subnet_ids = module.vpc.private_subnets
}

resource "aws_security_group" "rds" {
  name_prefix = "expensotrack-rds-"
  vpc_id      = module.vpc.vpc_id

  ingress {
    from_port       = 1433
    to_port         = 1433
    protocol        = "tcp"
    security_groups = [aws_security_group.eb.id]
  }
  egress { from_port = 0; to_port = 0; protocol = "-1"; cidr_blocks = ["0.0.0.0/0"] }
}

resource "aws_db_instance" "sqlserver" {
  identifier              = "expensotrack-db"
  engine                  = "sqlserver-se"
  engine_version          = "15.00"
  instance_class          = "db.t3.medium"
  allocated_storage       = 100
  max_allocated_storage   = 500
  storage_encrypted       = true
  multi_az                = true
  db_subnet_group_name    = aws_db_subnet_group.main.name
  vpc_security_group_ids  = [aws_security_group.rds.id]
  username                = var.db_username
  password                = var.db_password
  skip_final_snapshot     = false
  final_snapshot_identifier = "expensotrack-final-snapshot"
  backup_retention_period = 7

  tags = { Project = "ExpensoTrack", Environment = var.environment }
}

# Elastic Beanstalk
resource "aws_security_group" "eb" {
  name_prefix = "expensotrack-eb-"
  vpc_id      = module.vpc.vpc_id

  ingress { from_port = 80; to_port = 80; protocol = "tcp"; cidr_blocks = ["0.0.0.0/0"] }
  ingress { from_port = 443; to_port = 443; protocol = "tcp"; cidr_blocks = ["0.0.0.0/0"] }
  egress  { from_port = 0; to_port = 0; protocol = "-1"; cidr_blocks = ["0.0.0.0/0"] }
}

resource "aws_elastic_beanstalk_application" "api" {
  name        = "expensotrack-api"
  description = "ExpensoTrack .NET 8 API"
}

resource "aws_elastic_beanstalk_environment" "api" {
  name                = "expensotrack-api-${var.environment}"
  application         = aws_elastic_beanstalk_application.api.name
  solution_stack_name = "64bit Amazon Linux 2023 v3.1.0 running .NET 8"

  setting { namespace = "aws:ec2:vpc";           name = "VPCId";            value = module.vpc.vpc_id }
  setting { namespace = "aws:ec2:vpc";           name = "Subnets";          value = join(",", module.vpc.public_subnets) }
  setting { namespace = "aws:autoscaling:launchconfiguration"; name = "InstanceType"; value = "t3.medium" }
  setting { namespace = "aws:autoscaling:asg";   name = "MinSize";          value = "2" }
  setting { namespace = "aws:autoscaling:asg";   name = "MaxSize";          value = "4" }
  setting { namespace = "aws:elasticbeanstalk:environment"; name = "EnvironmentType"; value = "LoadBalanced" }

  tags = { Project = "ExpensoTrack", Environment = var.environment }
}

# S3 + CloudFront for Angular SPA
resource "aws_s3_bucket" "frontend" {
  bucket = "expensotrack-frontend-${var.environment}"
  tags   = { Project = "ExpensoTrack" }
}

resource "aws_s3_bucket_website_configuration" "frontend" {
  bucket = aws_s3_bucket.frontend.id
  index_document { suffix = "index.html" }
  error_document { key = "index.html" }
}

resource "aws_s3_bucket_public_access_block" "frontend" {
  bucket                  = aws_s3_bucket.frontend.id
  block_public_acls       = false
  block_public_policy     = false
  ignore_public_acls      = false
  restrict_public_buckets = false
}

resource "aws_s3_bucket_policy" "frontend" {
  bucket = aws_s3_bucket.frontend.id
  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Sid       = "PublicRead"
      Effect    = "Allow"
      Principal = { AWS = aws_cloudfront_origin_access_identity.oai.iam_arn }
      Action    = "s3:GetObject"
      Resource  = "${aws_s3_bucket.frontend.arn}/*"
    }]
  })
}

resource "aws_cloudfront_origin_access_identity" "oai" {
  comment = "ExpensoTrack OAI"
}

resource "aws_cloudfront_distribution" "frontend" {
  enabled             = true
  default_root_object = "index.html"

  origin {
    domain_name = aws_s3_bucket.frontend.bucket_regional_domain_name
    origin_id   = "S3-expensotrack-frontend"
    s3_origin_config { origin_access_identity = aws_cloudfront_origin_access_identity.oai.cloudfront_access_identity_path }
  }

  default_cache_behavior {
    allowed_methods  = ["GET", "HEAD"]
    cached_methods   = ["GET", "HEAD"]
    target_origin_id = "S3-expensotrack-frontend"
    viewer_protocol_policy = "redirect-to-https"
    forwarded_values { query_string = false; cookies { forward = "none" } }
  }

  custom_error_response { error_code = 404; response_code = 200; response_page_path = "/index.html" }
  custom_error_response { error_code = 403; response_code = 200; response_page_path = "/index.html" }

  restrictions { geo_restriction { restriction_type = "none" } }
  viewer_certificate { cloudfront_default_certificate = true }

  tags = { Project = "ExpensoTrack" }
}

# IAM Role for EB
resource "aws_iam_role" "eb_role" {
  name = "expensotrack-eb-role"
  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{ Action = "sts:AssumeRole", Effect = "Allow", Principal = { Service = "ec2.amazonaws.com" } }]
  })
}

resource "aws_iam_role_policy_attachment" "eb_web" {
  role       = aws_iam_role.eb_role.name
  policy_arn = "arn:aws:iam::aws:policy/AWSElasticBeanstalkWebTier"
}

resource "aws_iam_instance_profile" "eb_profile" {
  name = "expensotrack-eb-profile"
  role = aws_iam_role.eb_role.name
}

# Redshift Cluster
resource "aws_redshift_subnet_group" "main" {
  name       = "expensotrack-redshift"
  subnet_ids = module.vpc.private_subnets
}

resource "aws_security_group" "redshift" {
  name_prefix = "expensotrack-redshift-"
  vpc_id      = module.vpc.vpc_id
  ingress { from_port = 5439; to_port = 5439; protocol = "tcp"; security_groups = [aws_security_group.eb.id] }
  egress  { from_port = 0; to_port = 0; protocol = "-1"; cidr_blocks = ["0.0.0.0/0"] }
}

resource "aws_redshift_cluster" "analytics" {
  cluster_identifier  = "expensotrack-analytics"
  database_name       = "expensotrack_dw"
  master_username     = var.redshift_username
  master_password     = var.redshift_password
  node_type           = "dc2.large"
  number_of_nodes     = 2
  cluster_subnet_group_name = aws_redshift_subnet_group.main.name
  vpc_security_group_ids    = [aws_security_group.redshift.id]
  skip_final_snapshot = true

  tags = { Project = "ExpensoTrack" }
}
