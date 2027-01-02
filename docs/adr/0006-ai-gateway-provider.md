# ADR 0006 — The bundled gateway adapter is OpenAI-compatible

- Status: Accepted
- Date: 2027-01-02
- Deciders: atlas-maintainers
- Supersedes: [ADR 0003](./0003-portic-community-module.md)

## Context

[ADR 0003](./0003-portic-community-module.md) added an opt-in adapter for the Portic gateway, using
Portic's own request format. Portic is discontinued before anyone took it into use. Mature
open-source gateways, such as [agentgateway](https://github.com/agentgateway/agentgateway), already
offer an OpenAI-compatible API.

## Decision

1. The `IAiProviderExtension` seam from ADR 0003 stays unchanged.
2. `Atlas.Fabric.Portic` is replaced by `Atlas.Fabric.AiGateway`, which calls
   `/v1/chat/completions` with an optional bearer key. No product-specific gateway is assumed.
3. Configuration moves to `Atlas:AiGateway` (`BaseUrl`, `Model`, `ApiKey`, `MaxTokens`) and the
   provider id is `gateway`. There is no compatibility shim for the old names.
4. The adapter stays opt-in: without `Atlas:AiGateway:BaseUrl` it is not registered.

## Threat model: data egress

Every request sent through this provider, including the grounding facts and the user's question,
leaves Atlas for the configured gateway and, through it, the model provider behind it. The endpoint
is always supplied by the operator, who is responsible for its data residency and privacy terms. Use
HTTPS. The gateway key is deployment configuration and is not shown to tenants or logged by Atlas.
