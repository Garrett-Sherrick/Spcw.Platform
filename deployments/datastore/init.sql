CREATE TABLE IF NOT EXISTS platform_audit_logs (
    event_id UUID PRIMARY KEY,
    source_system VARCHAR(100) NOT NULL,
    event_type VARCHAR(100) NOT NULL,
    timestamp_utc TIMESTAMP WITH TIME ZONE NOT NULL,
    actor_id VARCHAR(150) NOT NULL,
    payload_json JSONB NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_audit_logs_system_type ON platform_audit_logs (source_system, event_type);
CREATE INDEX IF NOT EXISTS idx_audit_logs_timestamp ON platform_audit_logs (timestamp_utc DESC);