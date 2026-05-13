output "api_endpoint" {
  value = aws_elastic_beanstalk_environment.api.endpoint_url
}

output "cloudfront_domain" {
  value = aws_cloudfront_distribution.frontend.domain_name
}

output "rds_endpoint" {
  value     = aws_db_instance.sqlserver.endpoint
  sensitive = true
}

output "redshift_endpoint" {
  value     = aws_redshift_cluster.analytics.endpoint
  sensitive = true
}

output "s3_bucket" {
  value = aws_s3_bucket.frontend.bucket
}

output "cloudfront_distribution_id" {
  value = aws_cloudfront_distribution.frontend.id
}
